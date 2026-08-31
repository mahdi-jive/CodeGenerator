using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.StoredProcedure;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.StoredProcedure.Parameter;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.Table;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.Table.Column;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.Table.Index;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.Table.StoredProcedure;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Models
{
    public sealed class TableGenerationModel
    {
        private TableGenerationModel(
            string rootNameSpace,
            ITable table,
            IReadOnlyList<IColumnTable> columns,
            IReadOnlyList<IColumnTable> primaryKeys,
            IReadOnlyList<GetByMethodModel> getByMethods,
            IReadOnlyList<CustomProcedureModel> customProcedures)
        {
            RootNameSpace = rootNameSpace;
            Table = table;
            Columns = columns;
            PrimaryKeys = primaryKeys;
            GetByMethods = getByMethods;
            CustomProcedures = customProcedures;
        }

        public string RootNameSpace { get; }
        public ITable Table { get; }
        public IReadOnlyList<IColumnTable> Columns { get; }
        public IReadOnlyList<IColumnTable> PrimaryKeys { get; }
        public IColumnTable PrimaryKey => PrimaryKeys[0];
        public IReadOnlyList<IColumnTable> ColumnsWithoutIdentity => Columns.Where(c => !c.IsIdentity).ToList();
        public IReadOnlyList<IColumnTable> InsertColumns => Columns.Where(c => !c.IsComputed && !c.IsRowGuid).ToList();
        public IReadOnlyList<GetByMethodModel> GetByMethods { get; }
        public IReadOnlyList<CustomProcedureModel> CustomProcedures { get; }

        public static async Task<TableGenerationModel> CreateAsync(string rootNameSpace, ITable table)
        {
            var columns = (await table.Columns).DistinctBy(c => c.Name).OrderBy(c => c.Name).ToList();
            var primaryKeys = columns.Where(c => c.IsPrimaryKey).ToList();
            if (primaryKeys.Count == 0)
                throw new InvalidOperationException($"Table '{table.Name}' has no primary key.");

            var relations = (await table.Relations).ToList();
            var indexes = (await table.Indexs).ToList();
            var storedProcedures = (await table.StoredProcedures).ToList();

            var usedGetByNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var getByMethods = new List<GetByMethodModel>();

            var pkMethodName = "GetBy" + string.Concat(primaryKeys.Select(c => c.NamePascal));
            var tableTypeName = table.NamePascal;
            getByMethods.Add(new GetByMethodModel(pkMethodName, tableTypeName, primaryKeys, returnsList: false, isPrimaryKey: true, emitIdAlias: !primaryKeys.Any(c => c.NamePascal.Equals("Id", StringComparison.OrdinalIgnoreCase))));
            usedGetByNames.Add(pkMethodName);
            if (getByMethods[0].EmitIdAlias)
                usedGetByNames.Add("GetById");

            foreach (var relation in relations.OrderBy(r => r.ColumnNamePascal))
            {
                var column = columns.FirstOrDefault(c => c.ObjectId == relation.ColumnId || c.Name.Equals(relation.ColumnName, StringComparison.OrdinalIgnoreCase));
                if (column == null || column.IsPrimaryKey)
                    continue;

                var methodName = "GetBy" + column.NamePascal;
                if (!usedGetByNames.Add(methodName))
                    continue;

                getByMethods.Add(new GetByMethodModel(methodName, tableTypeName, new[] { column }, returnsList: true, isPrimaryKey: false, emitIdAlias: false));
            }

            foreach (var index in indexes.Where(i => !i.IsPrimaryKey).OrderBy(i => i.Name))
            {
                var indexColumns = (await table.GetColumnsIndexAsync(index)).DistinctBy(c => c.Name).ToList();
                if (indexColumns.Count == 0)
                    continue;

                var methodName = "GetBy" + string.Concat(indexColumns.Select(c => c.NamePascal));
                if (!usedGetByNames.Add(methodName))
                    continue;

                getByMethods.Add(new GetByMethodModel(methodName, tableTypeName, indexColumns, returnsList: false, isPrimaryKey: false, emitIdAlias: false));
            }

            var customProcedures = new List<CustomProcedureModel>();
            foreach (var storedProcedure in storedProcedures.Where(s => s.Name.StartsWith("sp_", StringComparison.OrdinalIgnoreCase)).OrderBy(s => s.Name))
            {
                var parameters = (await storedProcedure.ParametersInfo).OrderBy(p => p.ParameterOrder).ToList();
                var output = await table.GetOutputStoredProceduresAsync(storedProcedure);
                var methodName = table.GetMethodNameStoredProcedures(storedProcedure);
                customProcedures.Add(new CustomProcedureModel(storedProcedure, methodName, parameters, output));
            }

            return new TableGenerationModel(rootNameSpace, table, columns, primaryKeys, getByMethods, customProcedures);
        }

        public static string CSharpType(IColumnTable column)
        {
            return CSharpType(column.DataType, column.IsNullable);
        }

        public static string CSharpType(DataTypeSql dataType, bool isNullable)
        {
            var baseType = dataType.CSharpType;
            if (baseType == "string" || baseType == "object" || baseType.EndsWith("[]") || baseType == "DataTable")
                return baseType;
            return isNullable ? baseType + "?" : baseType;
        }

        public static string ReaderGet(IColumnTable column, string ordinalExpression)
        {
            return column.DataType.DataTypeSqlEnum switch
            {
                DataTypeSqlEnum.tinyint => $"reader.GetByte({ordinalExpression})",
                DataTypeSqlEnum.smallint => $"reader.GetInt16({ordinalExpression})",
                DataTypeSqlEnum.intSql => $"reader.GetInt32({ordinalExpression})",
                DataTypeSqlEnum.bigint => $"reader.GetInt64({ordinalExpression})",
                DataTypeSqlEnum.bit => $"reader.GetBoolean({ordinalExpression})",
                DataTypeSqlEnum.decimalSql or DataTypeSqlEnum.numeric or DataTypeSqlEnum.money or DataTypeSqlEnum.smallmoney => $"reader.GetDecimal({ordinalExpression})",
                DataTypeSqlEnum.floatSql => $"reader.GetDouble({ordinalExpression})",
                DataTypeSqlEnum.real => $"reader.GetFloat({ordinalExpression})",
                DataTypeSqlEnum.charSql or DataTypeSqlEnum.varchar or DataTypeSqlEnum.text or DataTypeSqlEnum.nchar or DataTypeSqlEnum.nvarchar or DataTypeSqlEnum.ntext or DataTypeSqlEnum.xml => $"reader.GetString({ordinalExpression})",
                DataTypeSqlEnum.uniqueidentifier => $"reader.GetGuid({ordinalExpression})",
                DataTypeSqlEnum.date or DataTypeSqlEnum.datetime or DataTypeSqlEnum.datetime2 or DataTypeSqlEnum.smalldatetime => $"reader.GetDateTime({ordinalExpression})",
                DataTypeSqlEnum.time => $"(TimeSpan)reader.GetValue({ordinalExpression})",
                DataTypeSqlEnum.datetimeoffset => $"(DateTimeOffset)reader.GetValue({ordinalExpression})",
                DataTypeSqlEnum.binary or DataTypeSqlEnum.varbinary or DataTypeSqlEnum.image or DataTypeSqlEnum.rowversion or DataTypeSqlEnum.timestamp => $"(byte[])reader.GetValue({ordinalExpression})",
                _ => $"reader.GetValue({ordinalExpression}) == DBNull.Value ? default({CSharpType(column)}) : ({CSharpType(column)})reader.GetValue({ordinalExpression})"
            };
        }

        public static string AddParameterDbType(DataTypeSql dataType)
        {
            return dataType.DbTypeCode == "SqlDbType.Structured" ? "DbType.Object" : dataType.DbTypeCode;
        }

        public static string ParameterName(string name)
        {
            name = name.TrimStart('@');
            return "@" + name;
        }
    }

    public sealed class GetByMethodModel
    {
        public GetByMethodModel(string methodName, string tableTypeName, IReadOnlyList<IColumnTable> columns, bool returnsList, bool isPrimaryKey, bool emitIdAlias)
        {
            MethodName = methodName;
            TableTypeName = tableTypeName;
            Columns = columns;
            ReturnsList = returnsList;
            IsPrimaryKey = isPrimaryKey;
            EmitIdAlias = emitIdAlias;
        }

        public string MethodName { get; }
        public string TableTypeName { get; }
        public IReadOnlyList<IColumnTable> Columns { get; }
        public bool ReturnsList { get; }
        public bool IsPrimaryKey { get; }
        public bool EmitIdAlias { get; }
        public string StoredProcedureSuffix => "GetBy" + string.Concat(Columns.Select(c => c.NamePascal));
        public string ReturnType => ReturnsList ? $"TList<{TableTypeName}>" : TableTypeName;
        public string AsyncReturnType => ReturnsList ? $"Task<TList<{TableTypeName}>>" : $"Task<{TableTypeName}>";

        public string TypedColumnParameters()
        {
            return string.Join(", ", Columns.Select(c => $"{TableGenerationModel.CSharpType(c)} _{c.NameCamel}"));
        }

        public string UntypedColumnParameters()
        {
            return string.Join(", ", Columns.Select(c => $"_{c.NameCamel}"));
        }
    }

    public sealed class CustomProcedureModel
    {
        public CustomProcedureModel(IStoredProcedure storedProcedure, string methodName, IReadOnlyList<IParameterProcedure> parameters, IOutputProcedure output)
        {
            StoredProcedure = storedProcedure;
            MethodName = methodName;
            Parameters = parameters;
            Output = output;
        }

        public IStoredProcedure StoredProcedure { get; }
        public string MethodName { get; }
        public IReadOnlyList<IParameterProcedure> Parameters { get; }
        public IOutputProcedure Output { get; }

        public string ReturnType
        {
            get
            {
                return Output.State switch
                {
                    OutputProcedureState.Void => "void",
                    OutputProcedureState.DataSet => "DataSet",
                    OutputProcedureState.Entity => Output.Table.NamePascal,
                    OutputProcedureState.TList or OutputProcedureState.VList or OutputProcedureState.Enumerable => $"TList<{Output.Table.NamePascal}>",
                    _ => "void"
                };
            }
        }

        public bool ReturnsVoid => Output.State == OutputProcedureState.Void;
        public bool ReturnsDataSet => Output.State == OutputProcedureState.DataSet;
        public bool ReturnsEntity => Output.State == OutputProcedureState.Entity;
        public bool ReturnsList => Output.State == OutputProcedureState.TList
            || Output.State == OutputProcedureState.VList
            || Output.State == OutputProcedureState.Enumerable;

        public string TypedParameters(bool includeTransaction)
        {
            var parts = new List<string>();
            if (includeTransaction)
                parts.Add("ITransactionManager transManager");
            foreach (var parameter in Parameters)
                parts.Add(parameter.ToStringParamsCSharpType());
            return string.Join(", ", parts);
        }

        public string UntypedParameters(bool includeTransaction)
        {
            var parts = new List<string>();
            if (includeTransaction)
                parts.Add("transManager");
            foreach (var parameter in Parameters)
                parts.Add(parameter.ToStringParamsWithoutType());
            return string.Join(", ", parts);
        }

        public string CallFromNonTransaction()
        {
            var parts = new List<string> { "null" };
            foreach (var parameter in Parameters)
                parts.Add(parameter.ToStringParamsWithoutType());
            return string.Join(", ", parts);
        }
    }
}
