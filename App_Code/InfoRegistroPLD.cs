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
/// Descripción breve de InfoAcreditado
/// </summary>
public class InfoRegistroPLD
{
    Engine oE = new Engine();
    Parameters oP = new Parameters();
    private string cdgEmpresa;

    public InfoRegistroPLD()
    {
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA ALERTA DE PLD CONSULTADA
    public string getInfoAlertaPLD(string fecha, string sec)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string queryTipo = string.Empty;
        string empresa = cdgEmpresa;

        string query = "SELECT PA.* " +
                       ",TO_CHAR(PA.ALTA,'DD/MM/YYYY') FALTA " +
                       ",CASE WHEN PA.CDGCL IS NOT NULL THEN " +
                       "    NOMBREC(PA.CDGEM,PA.CDGCL,'I','N',NULL,NULL,NULL,NULL) " +
                       "END NOMCL " +
                       ",CASE WHEN PA.CDGPE IS NOT NULL THEN " +
                       "    (SELECT NOMBREC(NULL,NULL,'I','N',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) FROM PE WHERE CDGEM = PA.CDGEM AND CODIGO = PA.CDGPE) " +
                       "END NOMPE " +
                       "FROM PLD_ALERTA PA " +
                       "WHERE PA.CDGEM = '" + empresa + "' " +
                       "AND PA.ALTA = '" + fecha + "' " +
                       "AND PA.SECUENCIA = '" + sec + "' ";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL CRITERIO DE RIESGO (PLD)
    public string getInfoCriterioRiesgo(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";

        string query = "SELECT * " +
                       "FROM CAT_CRITERIO_RIESGO " +
                       "WHERE CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getInfoParametrosPLD()
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string xml = "";

        string query = "SELECT NUM_PARC " +
                       ",MONTO_REF " +
                       ",NUM_TRANS " +
                       ",MONEDA " +
                       ",CORREO_OFICIAL " +
                       ",MONEDA_EXT " +
                       "FROM PARAMETROS_PLD " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND ESTATUS = 'A'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }
}
