using System.Drawing;
using System.Windows.Forms;
namespace Estadistica {
public partial class Ventana {
 private TextBox serie;
 private ListBox resultados;
 private Button procesar, limpiar;
 private Label titulo;
 private void InitializeComponent(){
 serie=new TextBox(); resultados=new ListBox(); procesar=new Button(); limpiar=new Button(); titulo=new Label();
 SuspendLayout();
 Text="Estadística descriptiva"; ClientSize=new Size(620,360); StartPosition=FormStartPosition.CenterScreen;
 titulo.Text="Ingrese números separados por comas"; titulo.AutoSize=true; titulo.Location=new Point(24,24);
 serie.SetBounds(24,52,570,28); procesar.SetBounds(24,95,120,32); limpiar.SetBounds(154,95,120,32);
 procesar.Text="Procesar"; limpiar.Text="Limpiar"; resultados.SetBounds(24,145,570,185);
 procesar.Click+=Procesar; limpiar.Click+=Limpiar; Controls.AddRange(new Control[]{titulo,serie,procesar,limpiar,resultados});
 AcceptButton=procesar; ResumeLayout(false); PerformLayout();
 }
}
}