using Azure;
using OfficeOpenXml;

namespace ps.domain.Helpers
{
    public class ExcelService
    {
        public Task<List<string>> Read(string filePath)
        {
            List<string> result = [];

            using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            using ExcelPackage package = new ExcelPackage(stream);

            foreach (var worksheet in package.Workbook.Worksheets)
            {
                int rows = worksheet.Dimension?.Rows ?? 0;
                int cols = worksheet.Dimension?.Columns ?? 0;

                for (int i = 2; i <= rows; i++) 
                {
                    var rowValues = new string[cols];

                    for (int j = 1; j <= cols; j++)
                    {
                        rowValues[j - 1] = worksheet.Cells[i, j].Text;
                    }
                    result.Add(string.Join(",", rowValues));
                }
            }

            return Task.FromResult(result);
        }
    }
}
