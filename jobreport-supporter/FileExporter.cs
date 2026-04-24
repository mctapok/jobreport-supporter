using System;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace LoopImpedanceGenerator
{
    public static class FileExporter
    {
        /// <summary>
        /// Сохраняет содержимое DataGridView в CSV файл с разделителем "точка с запятой"
        /// </summary>
        /// <param name="dgv">DataGridView для сохранения</param>
        /// <param name="defaultFileName">Имя файла по умолчанию</param>
        /// <returns>true - успешно, false - ошибка или отмена</returns>
        public static bool SaveDataGridViewToCsv(DataGridView dgv, string defaultFileName)
        {
            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                sfd.FileName = defaultFileName;
                sfd.Title = "Сохранить таблицу в файл";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return false;

                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                    {
                        // Заголовки колонок
                        var headers = new System.Collections.Generic.List<string>();
                        foreach (DataGridViewColumn col in dgv.Columns)
                        {
                            headers.Add(col.HeaderText);
                        }
                        sw.WriteLine(string.Join(";", headers));

                        // Данные
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (row.IsNewRow) continue;
                            var cells = new System.Collections.Generic.List<string>();
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                string value = cell.Value?.ToString() ?? "";
                                if (value.Contains(";") || value.Contains("\""))
                                    value = "\"" + value.Replace("\"", "\"\"") + "\"";
                                cells.Add(value);
                            }
                            sw.WriteLine(string.Join(";", cells));
                        }
                    }
                    MessageBox.Show($"Таблица сохранена в файл:\n{sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}
