using System;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Xml;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel.Syndication;

/// <summary>
/// Descripción breve de InfoListado
/// </summary>
public class InfoListadoPLD
{
    Engine oE = new Engine();
    private string cdgEmpresa;

	public InfoListadoPLD()
	{
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
	}

    //EXTRAE EL LISTADO DE ALERTAS DE PLD 
    public string getListaAlertas(string estatus, string fecIni, string fecFin)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryFecIni = string.Empty;
        string queryFecFin = string.Empty;

        if (fecIni != "" && fecIni != null)
            queryFecIni = "AND TRUNC(PA.ALTA) >= '" + fecIni + "' ";
        if (fecFin != "" && fecFin != null)
            queryFecFin = "AND TRUNC(PA.ALTA) <= '" + fecFin + "' ";

        string query = "SELECT PA.* " +
                       ",CASE WHEN PA.CDGCL IS NOT NULL THEN " +
                       "  NOMBREC(PA.CDGEM,PA.CDGCL,'I','N',NULL,NULL,NULL,NULL) " +
                       "END NOMCL " +
                       ",TO_CHAR(PA.ALTA,'DD/MM/YYYY') FALTA " +
                       ",TO_CHAR(PA.FREGISTRO,'DD/MM/YYYY') FREG " +
                       ",AP.DESCRIPCION DESCALERTA " +
                       ",DECODE(PA.ESTATUS,'P','PENDIENTE','C','CONCLUIDO') DESCESTATUS " +
                       ",(SELECT NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) FROM PE WHERE CDGEM = PA.CDGEM AND CODIGO = PA.REGISTROPE) NOMREGPE " +
                       ",(SELECT NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) FROM PE WHERE CDGEM = PA.CDGEM AND CODIGO = PA.ACTUALIZAPE) NOMACTPE " +
                       ",(CASE WHEN REPORTADO = 'N' THEN 1 " +
                              "ELSE 0 END) NOREP " +
                       ",(CASE WHEN REPORTADO = 'S' THEN 1 " +
                              "ELSE 0 END) REP " +
                       "FROM PLD_ALERTA PA, CAT_ALERTA_PLD AP " +
                       "WHERE PA.CDGEM = '" + empresa + "' " +
                       "AND PA.ESTATUS = '" + estatus + "' " +
                       queryFecIni +
                       queryFecFin +
                       "AND AP.CODIGO = PA.CDGAL " +
                       "ORDER BY PA.ALTA, PA.CDGCL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }
}
