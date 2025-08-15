using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Oracle.DataAccess.Client;

/// <summary>
/// Summary description for Parameters
/// </summary>
public class Parameters
{
    public Parameters()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    
    #region ORACLE_PARAMETERS

    public OracleParameter[] ParamsAccionAcred(int tipo, string empresa, string usuario, string grupo, string codigo, string coord, string nombre, string segNombre,
                                               string aPaterno, string aMaterno, string sexo, DateTime fecha, string pais, string entFed, string nac,
                                               string rfc, string curp, string ife, string calle, string entreCalles, string telefono, string dirEntFed, string munic,
                                               string localidad, string colonia, string edoCivil, string nivelEsc, int depend, int marca, string causa, int enano,
                                               decimal cantEnano, string asesor, string recuperador)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("pCALLE", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCOL", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("pEDOCIVIL", OracleDbType.Varchar2),
                                               new OracleParameter("pIFE", OracleDbType.Varchar2),
                                               new OracleParameter("pNACIMIENTO", OracleDbType.Date),
                                               new OracleParameter("pNIVESCOLAR", OracleDbType.Varchar2),
                                               new OracleParameter("pPRIMAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pRFC", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pSEXO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGPAI", OracleDbType.Varchar2),
                                               new OracleParameter("pNACIONALIDAD", OracleDbType.Varchar2),
                                               new OracleParameter("pNACIOPAI", OracleDbType.Varchar2),
                                               new OracleParameter("pNACIOEF", OracleDbType.Varchar2),
                                               new OracleParameter("pACTUALIZAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pNODEPEND", OracleDbType.Int32),
                                               new OracleParameter("pNOMBRE1", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMBRE2", OracleDbType.Varchar2),
                                               new OracleParameter("pACTUALIZACPE", OracleDbType.Varchar2),
                                               new OracleParameter("pACTUALIZARPE", OracleDbType.Varchar2),
                                               new OracleParameter("pCURP", OracleDbType.Varchar2),
                                               new OracleParameter("pOpera", OracleDbType.Int32),
                                               new OracleParameter("pENTRECALLES", OracleDbType.Varchar2),
                                               new OracleParameter("pTELEFONO", OracleDbType.Varchar2),
                                               new OracleParameter("pMARCA", OracleDbType.Int32),
                                               new OracleParameter("pCAUSA", OracleDbType.Varchar2),
                                               new OracleParameter("pENANO", OracleDbType.Int32),               
                                               new OracleParameter("pCANTENANO", OracleDbType.Decimal),
                                               new OracleParameter("pCDGOCPE", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGPRPE", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = codigo;
        OracleParameters[3].Value = coord;
        OracleParameters[4].Value = calle;
        OracleParameters[5].Value = colonia;
        OracleParameters[6].Value = dirEntFed;
        OracleParameters[7].Value = localidad;
        OracleParameters[8].Value = munic;
        OracleParameters[9].Value = edoCivil;
        OracleParameters[10].Value = ife;
        OracleParameters[11].Value = fecha;
        OracleParameters[12].Value = nivelEsc;
        OracleParameters[13].Value = aPaterno;
        OracleParameters[14].Value = rfc;
        OracleParameters[15].Value = aMaterno;
        OracleParameters[16].Value = sexo;
        OracleParameters[17].Value = pais;
        OracleParameters[18].Value = nac;
        OracleParameters[19].Value = pais;
        OracleParameters[20].Value = entFed;
        OracleParameters[21].Value = usuario;
        OracleParameters[22].Value = depend;
        OracleParameters[23].Value = nombre;
        OracleParameters[24].Value = segNombre;
        OracleParameters[25].Value = usuario;
        OracleParameters[26].Value = usuario;
        OracleParameters[27].Value = curp;
        OracleParameters[28].Value = tipo;
        OracleParameters[29].Value = entreCalles;
        OracleParameters[30].Value = telefono;
        OracleParameters[31].Value = marca;
        OracleParameters[32].Value = causa;
        OracleParameters[33].Value = enano;
        OracleParameters[34].Value = cantEnano;
        OracleParameters[35].Value = asesor;
        OracleParameters[36].Value = recuperador;
        OracleParameters[37].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionAcuerdoAcred(int tipo, string empresa, string grupo, string ciclo, string clns, DateTime fecha, 
                                                      string acred, decimal monto, decimal pagoReal, string estatus, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmTIPOMOV", OracleDbType.Int32),
                                               new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmFMOVTO", OracleDbType.Date),
                                               new OracleParameter("prmCDGCL", OracleDbType.Varchar2),         
                                               new OracleParameter("prmPARCIALIDAD", OracleDbType.Decimal),
                                               new OracleParameter("prmPAGOREAL", OracleDbType.Decimal),
                                               new OracleParameter("prmESTATUS", OracleDbType.Varchar2),
                                               new OracleParameter("prmUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = tipo;
        OracleParameters[1].Value = empresa;
        OracleParameters[2].Value = grupo;
        OracleParameters[3].Value = ciclo;
        OracleParameters[4].Value = clns;
        OracleParameters[5].Value = fecha;
        OracleParameters[6].Value = acred;
        OracleParameters[7].Value = monto;
        OracleParameters[8].Value = pagoReal;
        OracleParameters[9].Value = estatus;
        OracleParameters[10].Value = usuario;
        OracleParameters[11].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionAcuerdoGrupo(int tipo, string empresa, string grupo, string ciclo, string clns, DateTime fecha, decimal monto,
                                                      decimal pagoReal, string estatus, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmTIPOMOV", OracleDbType.Int32),
                                               new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmFMOVTO", OracleDbType.Date),
                                               new OracleParameter("prmPARCIALIDAD", OracleDbType.Decimal),
                                               new OracleParameter("prmPAGOREAL", OracleDbType.Decimal),
                                               new OracleParameter("prmESTATUS", OracleDbType.Varchar2),
                                               new OracleParameter("prmUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = tipo;
        OracleParameters[1].Value = empresa;
        OracleParameters[2].Value = grupo;
        OracleParameters[3].Value = ciclo;
        OracleParameters[4].Value = clns;
        OracleParameters[5].Value = fecha;
        OracleParameters[6].Value = monto;
        OracleParameters[7].Value = pagoReal;
        OracleParameters[8].Value = estatus;
        OracleParameters[9].Value = usuario;
        OracleParameters[10].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionBitacoraOp(string empresa, string grupo, string ciclo, string coord, string actividad, string usuario, string acred)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGACT", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200) };
        
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = coord;
        OracleParameters[4].Value = actividad;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Value = acred;
        OracleParameters[7].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionCancCheque(int tipo, string empresa, string coord, string cuenta, string[] grupo, 
                                                    string[] ciclo, string[] clns, string[] acred, string[] cheque, string[] chequera, 
                                                    string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CICLO", OracleDbType.Varchar2), 
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_NOCHEQUE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmT_CHEQUERA", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[3].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[4].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[5].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[6].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[7].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[8].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = coord;
        OracleParameters[2].Value = cuenta;
        OracleParameters[3].Value = grupo;
        OracleParameters[4].Value = clns;
        OracleParameters[5].Value = ciclo;
        OracleParameters[6].Value = acred;
        OracleParameters[7].Value = cheque;
        OracleParameters[8].Value = chequera;
        OracleParameters[9].Value = usuario;
        OracleParameters[10].Value = tipo;
        OracleParameters[11].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionChequera(int tipo, string empresa, string coord, string cuenta, string chequera, 
                                                  string fecha, string chqIni, string chqFin, string estatus,
                                                  string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("pCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("pCHQINI", OracleDbType.Varchar2),
                                               new OracleParameter("pCHQFIN", OracleDbType.Varchar2),
                                               new OracleParameter("pESTATUS", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = coord;
        OracleParameters[2].Value = cuenta;
        OracleParameters[3].Value = chequera;
        OracleParameters[4].Value = fecha;
        OracleParameters[5].Value = chqIni;
        OracleParameters[6].Value = chqFin;
        OracleParameters[7].Value = estatus;
        OracleParameters[8].Value = usuario;
        OracleParameters[9].Value = tipo;
        OracleParameters[10].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionCiclo(int tipo, string empresa, string tipoProd, string prod, string ciclo,
                                               int plazo, decimal montoMax, decimal tasa, string cumpMonto)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTPC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPRC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmPLAZO", OracleDbType.Int32),
                                               new OracleParameter("prmMONTOMAX", OracleDbType.Decimal),
                                               new OracleParameter("prmTASA", OracleDbType.Decimal),
                                               new OracleParameter("prmCUMPMONTO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = tipoProd;
        OracleParameters[2].Value = prod;
        OracleParameters[3].Value = ciclo;
        OracleParameters[4].Value = plazo;
        OracleParameters[5].Value = montoMax;
        OracleParameters[6].Value = tasa;
        OracleParameters[7].Value = cumpMonto;
        OracleParameters[8].Value = tipo;
        OracleParameters[9].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionCol(int tipo, string entFed, string munic, string localidad, string codigo, string colonia, string codPostal, string pobreza)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCOLONIA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPOSTAL", OracleDbType.Varchar2),
                                               new OracleParameter("prmPOBREZA", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = entFed;
        OracleParameters[1].Value = munic;
        OracleParameters[2].Value = localidad;
        OracleParameters[3].Value = codigo;
        OracleParameters[4].Value = colonia;
        OracleParameters[5].Value = codPostal;
        OracleParameters[6].Value = pobreza;
        OracleParameters[7].Value = tipo;
        OracleParameters[8].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    /*public OracleParameter[] ParamsAccionControl(int tipo, string empresa, string grupo, string ciclo, int semana,
                                                 decimal pagoTeoGpo, decimal pagoRealGpo, decimal aportGpo, decimal devGpo, 
                                                 decimal ahorroGpo, decimal moraGpo, string observacion, string[] acred, 
                                                 decimal[] pagoTeo, decimal[] pagoReal, decimal[] aport, decimal[] devolucion, 
                                                 decimal[] ahorro, string[] asist, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSEMANA", OracleDbType.Int32),
                                               new OracleParameter("prmPAGOTEO", OracleDbType.Decimal),
                                               new OracleParameter("prmPAGOREAL", OracleDbType.Decimal),
                                               new OracleParameter("prmAPORT", OracleDbType.Decimal),
                                               new OracleParameter("prmDEVOLUCION", OracleDbType.Decimal),
                                               new OracleParameter("prmAHORRO", OracleDbType.Decimal),
                                               new OracleParameter("prmMORA", OracleDbType.Decimal),
                                               new OracleParameter("prmOBS", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_PAGOTEO", OracleDbType.Decimal),
                                               new OracleParameter("prmT_PAGOREAL", OracleDbType.Decimal),
                                               new OracleParameter("prmT_APORT", OracleDbType.Decimal),
                                               new OracleParameter("prmT_DEVOLUCION", OracleDbType.Decimal),
                                               new OracleParameter("prmT_AHORRO", OracleDbType.Decimal),
                                               new OracleParameter("prmT_ASIST", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[11].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[12].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[13].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[14].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[15].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[16].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[17].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = semana;
        OracleParameters[4].Value = pagoTeoGpo;
        OracleParameters[5].Value = pagoRealGpo;
        OracleParameters[6].Value = aportGpo;
        OracleParameters[7].Value = devGpo;
        OracleParameters[8].Value = ahorroGpo;
        OracleParameters[9].Value = moraGpo;
        OracleParameters[10].Value = observacion;

        OracleParameters[11].Value = acred;
        OracleParameters[12].Value = pagoTeo;
        OracleParameters[13].Value = pagoReal;
        OracleParameters[14].Value = aport;
        OracleParameters[15].Value = devolucion;
        OracleParameters[16].Value = ahorro;
        OracleParameters[17].Value = asist;

        OracleParameters[18].Value = usuario;
        OracleParameters[19].Value = tipo;

        OracleParameters[20].Direction = ParameterDirection.Output;      

        return OracleParameters;
    }*/
    
    public OracleParameter[] ParamsAccionControl(int tipo, string empresa, string grupo, string ciclo, int semana,
                                                 decimal pagoTeoGpo, decimal pagoRealGpo, decimal aportGpo, decimal devGpo, 
                                                 decimal ahorroGpo, decimal multaGpo, decimal moraGpo, string observacion, string[] acred, 
                                                 decimal[] pagoTeo, decimal[] pagoReal, decimal[] aport, decimal[] devolucion, 
                                                 decimal[] ahorro, decimal[] multa, string[] asist, string fecha, string sec, 
                                                 string tipoReg, string fechaAnt, string fechaReg, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSEMANA", OracleDbType.Int32),
                                               new OracleParameter("prmPAGOTEO", OracleDbType.Decimal),
                                               new OracleParameter("prmPAGOREAL", OracleDbType.Decimal),
                                               new OracleParameter("prmAPORT", OracleDbType.Decimal),
                                               new OracleParameter("prmDEVOLUCION", OracleDbType.Decimal),
                                               new OracleParameter("prmAHORRO", OracleDbType.Decimal),
                                               new OracleParameter("prmMULTA", OracleDbType.Decimal),
                                               new OracleParameter("prmMORA", OracleDbType.Decimal),
                                               new OracleParameter("prmOBS", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_PAGOTEO", OracleDbType.Decimal),
                                               new OracleParameter("prmT_PAGOREAL", OracleDbType.Decimal),
                                               new OracleParameter("prmT_APORT", OracleDbType.Decimal),
                                               new OracleParameter("prmT_DEVOLUCION", OracleDbType.Decimal),
                                               new OracleParameter("prmT_AHORRO", OracleDbType.Decimal),
                                               new OracleParameter("prmT_MULTA", OracleDbType.Decimal),
                                               new OracleParameter("prmT_ASIST", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmSEC", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOREG", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECANT", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECREG", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[12].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[13].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[14].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[15].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[16].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[17].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[18].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[19].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = semana;
        OracleParameters[4].Value = pagoTeoGpo;
        OracleParameters[5].Value = pagoRealGpo;
        OracleParameters[6].Value = aportGpo;
        OracleParameters[7].Value = devGpo;
        OracleParameters[8].Value = ahorroGpo;
        OracleParameters[9].Value = multaGpo;
        OracleParameters[10].Value = moraGpo;
        OracleParameters[11].Value = observacion;

        OracleParameters[12].Value = acred;
        OracleParameters[13].Value = pagoTeo;
        OracleParameters[14].Value = pagoReal;
        OracleParameters[15].Value = aport;
        OracleParameters[16].Value = devolucion;
        OracleParameters[17].Value = ahorro;
        OracleParameters[18].Value = multa;
        OracleParameters[19].Value = asist;

        OracleParameters[20].Value = fecha;
        OracleParameters[21].Value = sec;
        OracleParameters[22].Value = tipoReg;
        OracleParameters[23].Value = fechaAnt;
        OracleParameters[24].Value = fechaReg;

        OracleParameters[25].Value = usuario;
        OracleParameters[26].Value = tipo;

        OracleParameters[27].Direction = ParameterDirection.Output;      

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionCoord(int tipo, string empresa, string codReg, string codigo, string coord, string gerente, string calle, 
                                               string entFed, string munic, string localidad, string colonia, string telefono, string iva)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGRG", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCOORD", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCALLE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCOL", OracleDbType.Varchar2),
                                               new OracleParameter("prmTELEFONO", OracleDbType.Varchar2),
                                               new OracleParameter("prmIVA", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = codReg;
        OracleParameters[2].Value = codigo;
        OracleParameters[3].Value = coord;
        OracleParameters[4].Value = gerente;
        OracleParameters[5].Value = calle;
        OracleParameters[6].Value = entFed;
        OracleParameters[7].Value = munic;
        OracleParameters[8].Value = localidad;
        OracleParameters[9].Value = colonia;
        OracleParameters[10].Value = telefono;
        OracleParameters[11].Value = iva;
        OracleParameters[12].Value = tipo;
        OracleParameters[13].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionCuentaBancaria(string empresa, string instBanc, string sucBanc, string codigo, string numero, string nombre,
                                                        string titular, string favor, decimal saldo, string moneda, string tipoCta, string activa,
                                                        string usuario, int tipo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGIB", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGSB", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmNUMERO", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMBRE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmTITULAR", OracleDbType.Varchar2), 
                                               new OracleParameter("prmFAVOR", OracleDbType.Varchar2),
                                               new OracleParameter("prmSALDO", OracleDbType.Decimal),
                                               new OracleParameter("prmCDGMO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOCTA", OracleDbType.Varchar2),
                                               new OracleParameter("prmACTIVA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instBanc;
        OracleParameters[2].Value = sucBanc;
        OracleParameters[3].Value = codigo;
        OracleParameters[4].Value = numero;
        OracleParameters[5].Value = nombre;
        OracleParameters[6].Value = titular;
        OracleParameters[7].Value = favor;
        OracleParameters[8].Value = saldo;
        OracleParameters[9].Value = moneda;
        OracleParameters[10].Value = tipoCta;
        OracleParameters[11].Value = activa;
        OracleParameters[12].Value = usuario;
        OracleParameters[13].Value = tipo;
        OracleParameters[14].Direction = ParameterDirection.Output;


        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionDisposicion(string empresa, string orgFond, string lineaCred, string codigo, string contrato, 
                                                     string descripcion, string disposicion, decimal cantidad, int plazo, string pagoCap,  
                                                     string pagoInt, int graciaCap, int graciaInt, string usuario, int tipo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGORF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCONTRATO", OracleDbType.Varchar2),
                                               new OracleParameter("prmDESC", OracleDbType.Varchar2), 
                                               new OracleParameter("prmDISP", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCANTIDAD", OracleDbType.Decimal),
                                               new OracleParameter("prmPLAZO", OracleDbType.Int32),
                                               new OracleParameter("prmPAGOCAP", OracleDbType.Varchar2),
                                               new OracleParameter("prmPAGOINT", OracleDbType.Varchar2),
                                               new OracleParameter("prmGRACIACAP", OracleDbType.Int32),
                                               new OracleParameter("prmGRACIAINT", OracleDbType.Int32),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = orgFond;
        OracleParameters[2].Value = lineaCred;
        OracleParameters[3].Value = codigo;
        OracleParameters[4].Value = contrato;
        OracleParameters[5].Value = descripcion;
        OracleParameters[6].Value = disposicion;
        OracleParameters[7].Value = cantidad;
        OracleParameters[8].Value = plazo;
        OracleParameters[9].Value = pagoCap;
        OracleParameters[10].Value = pagoInt;
        OracleParameters[11].Value = graciaCap;
        OracleParameters[12].Value = graciaInt;
        OracleParameters[13].Value = usuario;
        OracleParameters[14].Value = tipo;
        OracleParameters[15].Direction = ParameterDirection.Output;


        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionGrupo(int tipo, string empresa, string codigo, string nombre, DateTime fecha, string coord, 
                                               string codPostal, string entidad, string munic, string localidad, string colonia,
                                               string promotor, string recup)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pTIPO", OracleDbType.Int32),
                                               new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMBRE", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCOL", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGPRPE", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGACPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = tipo;
        OracleParameters[1].Value = empresa;
        OracleParameters[2].Value = codigo;
        OracleParameters[3].Value = nombre;
        OracleParameters[4].Value = fecha;
        OracleParameters[5].Value = coord;
        OracleParameters[6].Value = entidad;
        OracleParameters[7].Value = munic;
        OracleParameters[8].Value = localidad;
        OracleParameters[9].Value = colonia;
        OracleParameters[10].Value = promotor;
        OracleParameters[11].Value = recup;
        OracleParameters[12].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionImpCheque(string empresa, string coord, string cuenta, string grupo,
                                                   string ciclo, string[] acred, string[] cheque, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2), 
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_NOCHEQUE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[5].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[6].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = coord;
        OracleParameters[2].Value = cuenta;
        OracleParameters[3].Value = grupo;
        OracleParameters[4].Value = ciclo;
        OracleParameters[5].Value = acred;
        OracleParameters[6].Value = cheque;
        OracleParameters[7].Value = usuario;
        OracleParameters[8].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionInst(int tipo, string empresa, string codigo, string descripcion, string tipoInst)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmDESC", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOINST", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = tipo;
        OracleParameters[1].Value = empresa;
        OracleParameters[2].Value = codigo;
        OracleParameters[3].Value = descripcion;
        OracleParameters[4].Value = tipoInst;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionLineaCred(string empresa, string orgFond, string codigo, string contrato, 
                                                   string descripcion, string otorgada, string instrumento, decimal cantidad, 
                                                   int plazo, decimal montoMax, int periodoRep, string pagoCap, string pagoInt, 
                                                   int graciaCap, int graciaInt, string tipoCred, string tipoRec, string recursos, 
                                                   string usuario, int tipo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGORF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCONTRATO", OracleDbType.Varchar2),     
                                               new OracleParameter("prmDESC", OracleDbType.Varchar2),
                                               new OracleParameter("prmOTORGADA", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCDGTI", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCANTIDAD", OracleDbType.Decimal),
                                               new OracleParameter("prmPLAZO", OracleDbType.Int32),
                                               new OracleParameter("prmMONTOMAX", OracleDbType.Decimal), 
                                               new OracleParameter("prmPERIODOREP", OracleDbType.Int32), 
                                               new OracleParameter("prmPAGOCAP", OracleDbType.Varchar2),
                                               new OracleParameter("prmPAGOINT", OracleDbType.Varchar2),
                                               new OracleParameter("prmGRACIACAP", OracleDbType.Int32),
                                               new OracleParameter("prmGRACIAINT", OracleDbType.Int32),
                                               new OracleParameter("prmTIPOCRED", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOREC", OracleDbType.Varchar2),
                                               new OracleParameter("prmRECURSOS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = orgFond;
        OracleParameters[2].Value = codigo;
        OracleParameters[3].Value = contrato;
        OracleParameters[4].Value = descripcion;
        OracleParameters[5].Value = otorgada;
        OracleParameters[6].Value = instrumento;
        OracleParameters[7].Value = cantidad;
        OracleParameters[8].Value = plazo;
        OracleParameters[9].Value = montoMax;
        OracleParameters[10].Value = periodoRep;
        OracleParameters[11].Value = pagoCap;
        OracleParameters[12].Value = pagoInt;
        OracleParameters[13].Value = graciaCap;
        OracleParameters[14].Value = graciaInt;
        OracleParameters[15].Value = tipoCred;
        OracleParameters[16].Value = tipoRec;
        OracleParameters[17].Value = recursos;
        OracleParameters[18].Value = usuario;
        OracleParameters[19].Value = tipo;
        OracleParameters[20].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionListaNegra(int tipo, string empresa, string curp, string causa, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCURP", OracleDbType.Varchar2),
                                               new OracleParameter("prmCAUSA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = tipo;
        OracleParameters[1].Value = empresa;
        OracleParameters[2].Value = curp;
        OracleParameters[3].Value = causa;
        OracleParameters[4].Value = usuario;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionLoc(int tipo, string entFed, string munic, string codigo, string localidad, string cdgTel, string tipoLoc)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmLOCALIDAD", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTEL", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOLOC", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = entFed;
        OracleParameters[1].Value = munic;
        OracleParameters[2].Value = codigo;
        OracleParameters[3].Value = localidad;
        OracleParameters[4].Value = cdgTel;
        OracleParameters[5].Value = tipoLoc;
        OracleParameters[6].Value = tipo;
        OracleParameters[7].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionModMesaDir(string empresa, string grupo, string ciclo, string presidente, string tesorero,
                                                   string secretario, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmPRESIDENTE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTESORERO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSECRETARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = presidente;
        OracleParameters[4].Value = tesorero;
        OracleParameters[5].Value = secretario;
        OracleParameters[6].Value = usuario;
        OracleParameters[7].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionModOrdenPago(string empresa, string grupo, string ciclo, string[] acred, string[] chqAcred, string usuario, string cuenta, string estatus)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_NOCHEQUE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmESTATUS", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[3].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[4].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = acred;
        OracleParameters[4].Value = chqAcred;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Value = cuenta;
        OracleParameters[7].Value = estatus;
        OracleParameters[8].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionModPrn(string empresa, string grupo, string ciclo, string fecha, int tipo, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = fecha;
        OracleParameters[4].Value = tipo;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionModTasa(string empresa, string cdgclns, string ciclo, string clns, string tipoProd, 
                                                 string prodCred, decimal tasa, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTPC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPCR", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASA", OracleDbType.Decimal),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = clns;
        OracleParameters[4].Value = tipoProd;
        OracleParameters[5].Value = prodCred;
        OracleParameters[6].Value = tasa;
        OracleParameters[7].Value = usuario;
        OracleParameters[8].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionOrdenPago(string empresa, string cdgclns, string ciclo, string clns, string[] acred, string[] chqAcred,
                                                   string fecha, string usuario, string cuenta)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_NOCHEQUE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[4].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[5].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = clns;
        OracleParameters[3].Value = ciclo;
        OracleParameters[4].Value = acred;
        OracleParameters[5].Value = chqAcred;
        OracleParameters[6].Value = fecha;
        OracleParameters[7].Value = usuario;
        OracleParameters[8].Value = cuenta;
        OracleParameters[9].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionOrgFond(string empresa, string codigo, string nombre, string segNombre, string aPaterno,
                                                 string aMaterno, string calle, string entFed, string munic, 
                                                 string localidad, string colonia, string telefono, string usuario, int tipo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMBRE1", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMBRE2", OracleDbType.Varchar2),
                                               new OracleParameter("prmPRIMAPE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmSEGAPE", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCALLE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLO", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCDGCOL", OracleDbType.Varchar2),
                                               new OracleParameter("prmTELEFONO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = codigo;
        OracleParameters[2].Value = nombre;
        OracleParameters[3].Value = segNombre;
        OracleParameters[4].Value = aPaterno;
        OracleParameters[5].Value = aMaterno;
        OracleParameters[6].Value = calle;
        OracleParameters[7].Value = entFed;
        OracleParameters[8].Value = munic;
        OracleParameters[9].Value = localidad;
        OracleParameters[10].Value = colonia;
        OracleParameters[11].Value = telefono;
        OracleParameters[12].Value = usuario;
        OracleParameters[13].Value = tipo;
        OracleParameters[14].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionProd(int tipo, string empresa, string tipoProdCred, string codigo, string nombre, string moneda,
                                              string tipoCred, string valido, decimal montoMinimo, decimal montoMaximo, decimal montoMinGrupal, 
                                              string periodicidad, int multPerio, int pagoCapital, int pagoInteres, int duracion, string fijaPer, 
                                              string fijaMultPer, string fijaPGC, string fijaPGI, string fijaPlazo, string metodoCobro, string formaDist,
                                              string instrumento, decimal interes, string fijaMCI, string fijaFDI, string fijaTas,
                                              string tasaFija, string factorTasa, string aplican, string metodoAplic, string fijaMAP,
                                              string fijaRec, string formaEntre, string fijaEnt)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOPROD", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMBRE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOCRED", OracleDbType.Varchar2),
                                               new OracleParameter("prmVALIDO", OracleDbType.Varchar2),
                                               new OracleParameter("prmMONTOMIN", OracleDbType.Decimal),
                                               new OracleParameter("prmMONTOMAX", OracleDbType.Decimal),
                                               new OracleParameter("prmMONTOMINNS", OracleDbType.Decimal),
                                               new OracleParameter("prmPERIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmMULTPER", OracleDbType.Int32),
                                               new OracleParameter("prmPAGOCAP", OracleDbType.Int32),
                                               new OracleParameter("prmPAGOINT", OracleDbType.Int32),
                                               new OracleParameter("prmPLAZO", OracleDbType.Int32),
                                               new OracleParameter("prmFIJAPER", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJAMULTPER", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJAPAGOCAP", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJAPAGOINT", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJAPLAZO", OracleDbType.Varchar2),
                                               new OracleParameter("prmMETCOBRO", OracleDbType.Varchar2),
                                               new OracleParameter("prmFORMADIST", OracleDbType.Varchar2),
                                               new OracleParameter("prmINSTRUMENTO", OracleDbType.Varchar2),
                                               new OracleParameter("prmINTERES", OracleDbType.Decimal),
                                               new OracleParameter("prmFIJAMCI", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJAFDI", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJATAS", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASAFIJA", OracleDbType.Varchar2),
                                               new OracleParameter("prmFACTORTASA", OracleDbType.Varchar2),
                                               new OracleParameter("prmAPLICAN", OracleDbType.Varchar2),
                                               new OracleParameter("prmMETAPLIC", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJAMAP", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJAREC", OracleDbType.Varchar2),
                                               new OracleParameter("prmFORMAENTRE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFIJAENT", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = tipoProdCred;
        OracleParameters[2].Value = codigo;
        OracleParameters[3].Value = nombre;
        OracleParameters[4].Value = moneda;
        OracleParameters[5].Value = tipoCred;
        OracleParameters[6].Value = valido;
        OracleParameters[7].Value = montoMinimo;
        OracleParameters[8].Value = montoMaximo;
        OracleParameters[9].Value = montoMinGrupal;
        OracleParameters[10].Value = periodicidad;
        OracleParameters[11].Value = multPerio;
        OracleParameters[12].Value = pagoCapital;
        OracleParameters[13].Value = pagoInteres;
        OracleParameters[14].Value = duracion;
        OracleParameters[15].Value = fijaPer;
        OracleParameters[16].Value = fijaMultPer;
        OracleParameters[17].Value = fijaPGC;
        OracleParameters[18].Value = fijaPGI;
        OracleParameters[19].Value = fijaPlazo;
        OracleParameters[20].Value = metodoCobro;
        OracleParameters[21].Value = formaDist;
        OracleParameters[22].Value = instrumento;
        OracleParameters[23].Value = interes;
        OracleParameters[24].Value = fijaMCI;
        OracleParameters[25].Value = fijaFDI;
        OracleParameters[26].Value = fijaTas;
        OracleParameters[27].Value = tasaFija;
        OracleParameters[28].Value = factorTasa;
        OracleParameters[29].Value = aplican;
        OracleParameters[30].Value = metodoAplic;
        OracleParameters[31].Value = fijaMAP;
        OracleParameters[32].Value = fijaRec;
        OracleParameters[33].Value = formaEntre;
        OracleParameters[34].Value = fijaEnt;
        OracleParameters[35].Value = tipo;
        OracleParameters[36].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionProy(string empresa, string tipoProy, string acred, string codigo, string nombre, DateTime fecha, string texto, 
                                              string giro, string sector, string actEco, string tipo, string grupo, string nomEmp, string rfc, string tamano)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOPROY", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMBRE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Date),
                                               new OracleParameter("prmTEXTO", OracleDbType.Varchar2),
                                               new OracleParameter("prmGIRO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSECTOR", OracleDbType.Varchar2),
                                               new OracleParameter("prmACTECO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCGDNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMEMP", OracleDbType.Varchar2),
                                               new OracleParameter("prmRFC", OracleDbType.Varchar2),
                                               new OracleParameter("prmTAMANO", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = tipoProy;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = codigo;
        OracleParameters[4].Value = nombre;
        OracleParameters[5].Value = fecha;
        OracleParameters[6].Value = texto;
        OracleParameters[7].Value = giro;
        OracleParameters[8].Value = sector;
        OracleParameters[9].Value = actEco;
        OracleParameters[10].Value = tipo;
        OracleParameters[11].Value = grupo;
        OracleParameters[12].Value = nomEmp;
        OracleParameters[13].Value = rfc;
        OracleParameters[14].Value = tamano;
        OracleParameters[15].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionEntPrnMas(string empresa, string grupo, string ciclo, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionEvSolic(string empresa, string grupo, string ciclo, string periodicidad, decimal cantSolic, decimal cantAutor, string diaJunta, int desfasePago, decimal tasa,
                                               int plazo, decimal pagoCapital, decimal pagoInteres, string instCred, string factorTasa, string metodoAplic, string metCobro, string distInt,
                                               string deposita, string situacion, string aplican, string entrega, string solicitud, string tipoProd, string prodCred, string moneda, string presidente,
                                               string tesorero, string secretario, string usuario, string formaEnt, string nombreCheq, int multPerio, string sucursal, string promotor, string tasaFija, string depositaSC,
                                               string domicilia, string[] acred, decimal[] montos, string[] proyInv, string[] situacionAcred, string[] rechazo, decimal[] cantAutorAcred, string calle, string entFed, 
                                               string munic, string localidad, string colonia, string horario, string reunion, string[] excepcion, string observacion, string[] excAcred, string[] lstAcred,
                                               string[] obsAcred, string insDoc, string integracion, string[] reporte)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmPERIODICIDAD", OracleDbType.Varchar2),
                                               new OracleParameter("prmCANTSOLIC", OracleDbType.Decimal),
                                               new OracleParameter("prmCANTAUTOR", OracleDbType.Decimal),
                                               new OracleParameter("prmDIAJUNTA", OracleDbType.Varchar2),
                                               new OracleParameter("prmDESFASEPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASA", OracleDbType.Varchar2),
                                               new OracleParameter("prmDURACION", OracleDbType.Varchar2),
                                               new OracleParameter("prmPERIGRCAP", OracleDbType.Varchar2),
                                               new OracleParameter("prmPERIGRINT", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTI", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASARECTAS", OracleDbType.Varchar2),
                                               new OracleParameter("prmMETRECA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMCI", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGFDI", OracleDbType.Varchar2),
                                               new OracleParameter("prmDEPOSITA", OracleDbType.Varchar2),
                                               new OracleParameter("prmSITUACION", OracleDbType.Varchar2),
                                               new OracleParameter("prmMODOAPLICARECA", OracleDbType.Varchar2),
                                               new OracleParameter("prmINICIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSOLICITUD", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTPC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPCR", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMO", OracleDbType.Varchar2),
                                               new OracleParameter("prmPRESIDENTE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTESORERO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSECRETARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmACTUALIZARPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFORMAENTREGA", OracleDbType.Varchar2),
                                               new OracleParameter("prmMULTPER", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNSPI_SN", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               //PENDIENTE VERIFICAR ORIGEN DE CAMPO
                                               new OracleParameter("prmCDGOCPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPRPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmPLAZOSOL", OracleDbType.Varchar2),

                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CANTSOLIC", OracleDbType.Decimal),
                                               new OracleParameter("prmT_CANTAUTOR", OracleDbType.Decimal),
                                               new OracleParameter("prmT_SITUACION", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_RECHAZO", OracleDbType.Varchar2),
                                               
                                               new OracleParameter("prmCLNSPI_SC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmDOMICILIA", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASARECFIJ", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGPI", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMBRECH", OracleDbType.Varchar2),
                                               new OracleParameter("prmLUGARCALLE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCOL", OracleDbType.Varchar2),
                                               new OracleParameter("prmHORARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmREUNION", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGEXC", OracleDbType.Varchar2),
                                               new OracleParameter("prmOBSERVACION", OracleDbType.Varchar2), 
                                               new OracleParameter("prmEXCACRED", OracleDbType.Varchar2),
                                               new OracleParameter("prmLSTACRED", OracleDbType.Varchar2),
                                               new OracleParameter("prmOBSACRED", OracleDbType.Varchar2),

                                               new OracleParameter("prmINSDOC", OracleDbType.Varchar2),
                                               new OracleParameter("prmINTEGRACION", OracleDbType.Varchar2), 
                                               new OracleParameter("prmT_REPORTE", OracleDbType.Varchar2),

                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[36].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[37].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[38].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[39].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[40].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        
        OracleParameters[45].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[54].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[56].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[57].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[58].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[61].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = periodicidad;
        OracleParameters[4].Value = cantSolic;
        OracleParameters[5].Value = cantAutor;
        OracleParameters[6].Value = diaJunta;
        OracleParameters[7].Value = desfasePago;
        OracleParameters[8].Value = tasa;
        OracleParameters[9].Value = plazo;
        OracleParameters[10].Value = pagoCapital;
        OracleParameters[11].Value = pagoInteres;
        OracleParameters[12].Value = instCred;
        OracleParameters[13].Value = factorTasa;
        OracleParameters[14].Value = metodoAplic;
        OracleParameters[15].Value = metCobro;
        OracleParameters[16].Value = distInt;
        OracleParameters[17].Value = deposita;
        OracleParameters[18].Value = situacion;
        OracleParameters[19].Value = aplican;
        OracleParameters[20].Value = entrega;
        OracleParameters[21].Value = solicitud;
        OracleParameters[22].Value = tipoProd;
        OracleParameters[23].Value = prodCred;
        OracleParameters[24].Value = moneda;
        OracleParameters[25].Value = presidente;
        OracleParameters[26].Value = tesorero;
        OracleParameters[27].Value = secretario;
        OracleParameters[28].Value = usuario;
        OracleParameters[29].Value = formaEnt;
        OracleParameters[30].Value = multPerio;
        OracleParameters[31].Value = deposita;
        OracleParameters[32].Value = sucursal;
        //VERIFICAR ORIGEN DE CAMPO
        OracleParameters[33].Value = promotor;
        OracleParameters[34].Value = promotor;
        OracleParameters[35].Value = plazo;

        OracleParameters[36].Value = acred;
        OracleParameters[37].Value = montos;
        OracleParameters[38].Value = cantAutorAcred;
        OracleParameters[39].Value = situacionAcred;
        OracleParameters[40].Value = rechazo;

        OracleParameters[41].Value = depositaSC;
        OracleParameters[42].Value = deposita;
        OracleParameters[43].Value = domicilia;
        OracleParameters[44].Value = tasaFija;

        OracleParameters[45].Value = proyInv;

        OracleParameters[46].Value = nombreCheq;
        OracleParameters[47].Value = calle;
        OracleParameters[48].Value = entFed;
        OracleParameters[49].Value = munic;
        OracleParameters[50].Value = localidad;
        OracleParameters[51].Value = colonia;
        OracleParameters[52].Value = horario;
        OracleParameters[53].Value = reunion;

        OracleParameters[54].Value = excepcion;
        OracleParameters[55].Value = observacion;
        OracleParameters[56].Value = excAcred;
        OracleParameters[57].Value = lstAcred;
        OracleParameters[58].Value = obsAcred;

        OracleParameters[59].Value = insDoc;
        OracleParameters[60].Value = integracion;
        OracleParameters[61].Value = reporte;

        OracleParameters[62].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionPrn(int tipo, string usuario, string empresa, string cdgclns, string ciclo, string clns, decimal cantEntre,
                                             decimal cantDevol, string situacion, string entrega, string solicitud, string[] acred, decimal[] cantEntreAcred,
                                             string[] situacionAcred)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCANTENTRE", OracleDbType.Decimal),
                                               new OracleParameter("prmCANTDEVOL", OracleDbType.Decimal),
                                               new OracleParameter("prmSITUACION", OracleDbType.Varchar2),
                                               new OracleParameter("prmINICIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSOLICITUD", OracleDbType.Varchar2),
                                              
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CANTENTRE", OracleDbType.Decimal),
                                               new OracleParameter("prmT_SITUACION", OracleDbType.Varchar2),
                                               
                                               new OracleParameter("prmUSUARIO", OracleDbType.Varchar2), 
                                               new OracleParameter("prmTIPO", OracleDbType.Int32), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[9].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[10].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[11].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = clns;
        OracleParameters[3].Value = ciclo;
        OracleParameters[4].Value = cantEntre;
        OracleParameters[5].Value = cantDevol;
        OracleParameters[6].Value = situacion;
        OracleParameters[7].Value = entrega;
        OracleParameters[8].Value = solicitud;

        OracleParameters[9].Value = acred;
        OracleParameters[10].Value = cantEntreAcred;
        OracleParameters[11].Value = situacionAcred;

        OracleParameters[12].Value = usuario;
        OracleParameters[13].Value = tipo;

        OracleParameters[14].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionReg(int tipo, string empresa, string codigo, string regional, string gerente, string calle, string entFed, 
                                             string munic, string localidad, string colonia, string telefono)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmREGIONAL", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCALLE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCOL", OracleDbType.Varchar2),
                                               new OracleParameter("prmTELEFONO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = codigo;
        OracleParameters[2].Value = regional;
        OracleParameters[3].Value = gerente;
        OracleParameters[4].Value = calle;
        OracleParameters[5].Value = entFed;
        OracleParameters[6].Value = munic;
        OracleParameters[7].Value = localidad;
        OracleParameters[8].Value = colonia;
        OracleParameters[9].Value = telefono;
        OracleParameters[10].Value = tipo;
        OracleParameters[11].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionSolic(int tipo, string empresa, string grupo, string ciclo, string periodicidad, decimal cantSolic, decimal cantAutor, string diaJunta, int desfasePago, decimal tasa,
                                               int plazo, decimal pagoCapital, decimal pagoInteres, string instCred, string factorTasa, string metodoAplic, string metCobro, string distInt,
                                               string deposita, string situacion, string aplican, string entrega, string solicitud, string tipoProd, string prodCred, string moneda, string presidente, 
                                               string tesorero, string secretario, string usuario, string formaEnt, string nombreCheq, string cdgCb, string tipoDes, int multPerio, string sucursal, 
                                               string promotor, string tasaFija, string depositaSC, string domicilia, string [] acred, decimal [] montos, string[] proyInv, int[] emplGenH, int[] emplGenM, 
                                               int[] emplSostH, int[] emplSostM, string calle, string entFed, string munic, string localidad, string colonia, string horario, string reunion,
                                               string[] sitAcred, string[] causaBaja)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmPERIODICIDAD", OracleDbType.Varchar2),
                                               new OracleParameter("prmCANTSOLIC", OracleDbType.Decimal),
                                               new OracleParameter("prmCANTAUTOR", OracleDbType.Decimal),
                                               new OracleParameter("prmDIAJUNTA", OracleDbType.Varchar2),
                                               new OracleParameter("prmDESFASEPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASA", OracleDbType.Varchar2),
                                               new OracleParameter("prmDURACION", OracleDbType.Varchar2),
                                               new OracleParameter("prmPERIGRCAP", OracleDbType.Varchar2),
                                               new OracleParameter("prmPERIGRINT", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTI", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASARECTAS", OracleDbType.Varchar2),
                                               new OracleParameter("prmMETRECA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMCI", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGFDI", OracleDbType.Varchar2),
                                               new OracleParameter("prmDEPOSITA", OracleDbType.Varchar2),
                                               new OracleParameter("prmSITUACION", OracleDbType.Varchar2),
                                               new OracleParameter("prmMODOAPLICARECA", OracleDbType.Varchar2),
                                               new OracleParameter("prmINICIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSOLICITUD", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTPC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPCR", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMO", OracleDbType.Varchar2),
                                               new OracleParameter("prmPRESIDENTE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTESORERO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSECRETARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmACTUALIZARPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFORMAENTREGA", OracleDbType.Varchar2),
                                               new OracleParameter("prmMULTPER", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNSPI_SN", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               //PENDIENTE VERIFICAR ORIGEN DE CAMPO
                                               new OracleParameter("prmCDGOCPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPRPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmPLAZOSOL", OracleDbType.Varchar2),

                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CANTSOLIC", OracleDbType.Decimal),
                                               
                                               new OracleParameter("prmCLNSPI_SC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmDOMICILIA", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASARECFIJ", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGPI", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMBRECH", OracleDbType.Varchar2),
                                               new OracleParameter("prmLUGARCALLE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCOL", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_EMPLGENH", OracleDbType.Int32), 
                                               new OracleParameter("prmT_EMPLGENM", OracleDbType.Int32),
                                               new OracleParameter("prmT_EMPLSOSTH", OracleDbType.Int32), 
                                               new OracleParameter("prmT_EMPLSOSTM", OracleDbType.Int32),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPODES", OracleDbType.Varchar2),

                                               new OracleParameter("prmHORARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmREUNION", OracleDbType.Varchar2), 
                                            
                                               new OracleParameter("prmT_SITACRED", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CAUSABAJA", OracleDbType.Varchar2),

                                               new OracleParameter("prmTIPO", OracleDbType.Int32), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[36].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[37].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[42].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[49].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[50].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[51].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[52].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[57].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[58].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = periodicidad;
        OracleParameters[4].Value = cantSolic;
        OracleParameters[5].Value = cantAutor;
        OracleParameters[6].Value = diaJunta;
        OracleParameters[7].Value = desfasePago;
        OracleParameters[8].Value = tasa;
        OracleParameters[9].Value = plazo;
        OracleParameters[10].Value = pagoCapital;
        OracleParameters[11].Value = pagoInteres;
        OracleParameters[12].Value = instCred;
        OracleParameters[13].Value = factorTasa;
        OracleParameters[14].Value = metodoAplic;
        OracleParameters[15].Value = metCobro;
        OracleParameters[16].Value = distInt;
        OracleParameters[17].Value = deposita;
        OracleParameters[18].Value = situacion;
        OracleParameters[19].Value = aplican;
        OracleParameters[20].Value = entrega;
        OracleParameters[21].Value = solicitud;
        OracleParameters[22].Value = tipoProd;
        OracleParameters[23].Value = prodCred;
        OracleParameters[24].Value = moneda;
        OracleParameters[25].Value = presidente;
        OracleParameters[26].Value = tesorero;
        OracleParameters[27].Value = secretario;
        OracleParameters[28].Value = usuario;
        OracleParameters[29].Value = formaEnt;
        OracleParameters[30].Value = multPerio;
        OracleParameters[31].Value = deposita;
        OracleParameters[32].Value = sucursal;
        //VERIFICAR ORIGEN DE CAMPO
        OracleParameters[33].Value = promotor;
        OracleParameters[34].Value = promotor;
        OracleParameters[35].Value = plazo;

        OracleParameters[36].Value = acred;
        OracleParameters[37].Value = montos; 

        OracleParameters[38].Value = depositaSC;
        OracleParameters[39].Value = deposita;
        OracleParameters[40].Value = domicilia;
        OracleParameters[41].Value = tasaFija;

        OracleParameters[42].Value = proyInv;

        OracleParameters[43].Value = nombreCheq;
        OracleParameters[44].Value = calle;
        OracleParameters[45].Value = entFed;
        OracleParameters[46].Value = munic;
        OracleParameters[47].Value = localidad;
        OracleParameters[48].Value = colonia;

        OracleParameters[49].Value = emplGenH;
        OracleParameters[50].Value = emplGenM;
        OracleParameters[51].Value = emplSostH;
        OracleParameters[52].Value = emplSostM;

        OracleParameters[53].Value = cdgCb;
        OracleParameters[54].Value = tipoDes;

        OracleParameters[55].Value = horario;
        OracleParameters[56].Value = reunion;

        OracleParameters[57].Value = sitAcred;
        OracleParameters[58].Value = causaBaja;

        OracleParameters[59].Value = tipo;

        OracleParameters[60].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionTasa(int tipo, string empresa, string instrumento, string valDesde, decimal tasa)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTI", OracleDbType.Varchar2),
                                               new OracleParameter("prmVALDESDE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTASA", OracleDbType.Decimal),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = tipo;
        OracleParameters[1].Value = empresa;
        OracleParameters[2].Value = instrumento;
        OracleParameters[3].Value = valDesde;
        OracleParameters[4].Value = tasa;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionTipoProd(int tipo, string empresa, string codigo, string nombre)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMBRE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = tipo;
        OracleParameters[1].Value = empresa;
        OracleParameters[2].Value = codigo;
        OracleParameters[3].Value = nombre;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAccionUnidad(string empresa, string codigo, string fecha, decimal valor, string abrev,
                                                string desc)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCODIGO", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmVALOR", OracleDbType.Decimal),
                                               new OracleParameter("prmABREV", OracleDbType.Varchar2),
                                               new OracleParameter("prmDESC", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = codigo;
        OracleParameters[2].Value = fecha;
        OracleParameters[3].Value = valor;
        OracleParameters[4].Value = abrev;
        OracleParameters[5].Value = desc;
        OracleParameters[6].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAgregaAcred(string empresa, string grupo, string acred, DateTime fecha)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECALTA", OracleDbType.Date),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = fecha;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaConsulta(string empresa, string instCred, string acred, string folioOtor, string folioCons, 
                                                string cadCons, string cadResp, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFOLIOOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pFOLIOCONS", OracleDbType.Varchar2),
                                               new OracleParameter("pCADCONS", OracleDbType.Clob),
                                               new OracleParameter("pCADRESP", OracleDbType.Clob),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = folioOtor;
        OracleParameters[4].Value = folioCons;
        OracleParameters[5].Value = cadCons;
        OracleParameters[6].Value = cadResp;
        OracleParameters[7].Value = usuario;
        OracleParameters[8].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegConsulta(string empresa, string instCred, string acred, string fecConsulta, string idBuro, string cveOtorga,
                                                   string nomOtorga, string telOtorga, string tipoContrato, string cveMoneda, decimal importe, 
                                                   string tipoRespons, string consNuevo, string resFinal)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECCONS", OracleDbType.Varchar2),
                                               new OracleParameter("pIDBURO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pTELOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPOCONT", OracleDbType.Varchar2), 
                                               new OracleParameter("pCDGMO", OracleDbType.Varchar2),
                                               new OracleParameter("pIMPORTE", OracleDbType.Decimal),
                                               new OracleParameter("pTIPORESP", OracleDbType.Varchar2),
                                               new OracleParameter("pCONSNUEVO", OracleDbType.Varchar2),
                                               new OracleParameter("pRESFINAL", OracleDbType.Varchar2),
                                               
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = fecConsulta;
        OracleParameters[4].Value = idBuro;
        OracleParameters[5].Value = cveOtorga;
        OracleParameters[6].Value = nomOtorga;
        OracleParameters[7].Value = telOtorga;
        OracleParameters[8].Value = tipoContrato;
        OracleParameters[9].Value = cveMoneda;
        OracleParameters[10].Value = importe;
        OracleParameters[11].Value = tipoRespons;
        OracleParameters[12].Value = consNuevo;
        OracleParameters[13].Value = resFinal;
        
        OracleParameters[14].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegCuenta(string empresa, string instCred, string acred, string fecAct, string regImp, string cveOtorga,
                                                 string nomOtorga, string idSIC, string cuenta, string tipoRespons, string tipoCuenta, 
                                                 string tipoContrato, string cveMoneda, decimal valorActivo, int numPagos, string frecPagos, 
                                                 decimal montoPagar, string fecCuenta, string fecUltPago, string fecUltCompra,
                                                 string fecCierreCta, string fecRep, string modoRep, string fecCtaCero, string garantia, 
                                                 decimal credMax, decimal saldoAct, decimal limCred, decimal saldoVenc, decimal pagosVenc, 
                                                 string formaPago, string histPago, string fecRecHistPago, string fecAntHistPago, 
                                                 string cveObs, int totalPagos, int totalPagosMOP02, int totalPagosMOP03, int totalPagosMOP04, 
                                                 int totalPagosMOP05, decimal impSaldoMora, string fecSaldoMora, string MOPHistorico, 
                                                 string fecRestruc, string anio1, string anio2, string anio3, string mes1, string mes2, string mes3,
                                                 string segMes1, string segMes2, string segMes3)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2), 
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECACT", OracleDbType.Varchar2),
                                               new OracleParameter("pREGIMP", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pSIC", OracleDbType.Varchar2),
                                               new OracleParameter("pCUENTA", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPORESP", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPOCTA", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPOCONT", OracleDbType.Varchar2), 
                                               new OracleParameter("pCDGMO", OracleDbType.Varchar2),
                                               new OracleParameter("pVALORACT", OracleDbType.Decimal),
                                               new OracleParameter("pNUMPAGOS", OracleDbType.Int32),
                                               new OracleParameter("pFRECPAGOS", OracleDbType.Varchar2),
                                               new OracleParameter("pMONTO", OracleDbType.Decimal),
                                               new OracleParameter("pFECCTA", OracleDbType.Varchar2),
                                               new OracleParameter("pFECULTPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pFECULTCOMP", OracleDbType.Varchar2),
                                               new OracleParameter("pFECFINCTA", OracleDbType.Varchar2),
                                               new OracleParameter("pFECREP", OracleDbType.Varchar2),
                                               new OracleParameter("pMODOREP", OracleDbType.Varchar2),
                                               new OracleParameter("pFECCTACERO", OracleDbType.Varchar2),
                                               new OracleParameter("pGARANTIA", OracleDbType.Varchar2),
                                               new OracleParameter("pCREDMAX", OracleDbType.Decimal),
                                               new OracleParameter("pSALDOACT", OracleDbType.Decimal),
                                               new OracleParameter("pLIMCRED", OracleDbType.Decimal),
                                               new OracleParameter("pSALDOVENC", OracleDbType.Decimal),
                                               new OracleParameter("pPAGOSVENC", OracleDbType.Decimal),
                                               new OracleParameter("pFORMAPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pHISTPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pFECRECHPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pFECANTHPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pCVEOBS", OracleDbType.Varchar2),
                                               new OracleParameter("pTOTALPAGOS", OracleDbType.Int32),
                                               new OracleParameter("pPAGOSMOP02", OracleDbType.Int32),
                                               new OracleParameter("pPAGOSMOP03", OracleDbType.Int32),
                                               new OracleParameter("pPAGOSMOP04", OracleDbType.Int32),
                                               new OracleParameter("pPAGOSMOP05", OracleDbType.Int32),
                                               new OracleParameter("pIMPSALDOMORA", OracleDbType.Decimal),
                                               new OracleParameter("pFECSALDOMORA", OracleDbType.Varchar2),
                                               new OracleParameter("pMOPHIST", OracleDbType.Varchar2),
                                               new OracleParameter("pFECREST", OracleDbType.Varchar2),

                                               new OracleParameter("pANIO1", OracleDbType.Varchar2),
                                               new OracleParameter("pANIO2", OracleDbType.Varchar2),
                                               new OracleParameter("pANIO3", OracleDbType.Varchar2),
                                               new OracleParameter("pMES1", OracleDbType.Varchar2),
                                               new OracleParameter("pMES2", OracleDbType.Varchar2),
                                               new OracleParameter("pMES3", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGMES1", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGMES2", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGMES3", OracleDbType.Varchar2),

                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = fecAct;
        OracleParameters[4].Value = regImp;
        OracleParameters[5].Value = cveOtorga;
        OracleParameters[6].Value = nomOtorga;
        OracleParameters[7].Value = idSIC;
        OracleParameters[8].Value = cuenta;
        OracleParameters[9].Value = tipoRespons;
        OracleParameters[10].Value = tipoCuenta;
        OracleParameters[11].Value = tipoContrato;
        OracleParameters[12].Value = cveMoneda;
        OracleParameters[13].Value = valorActivo;
        OracleParameters[14].Value = numPagos;
        OracleParameters[15].Value = frecPagos;
        OracleParameters[16].Value = montoPagar;
        OracleParameters[17].Value = fecCuenta;
        OracleParameters[18].Value = fecUltPago;
        OracleParameters[19].Value = fecUltCompra;
        OracleParameters[20].Value = fecCierreCta;
        OracleParameters[21].Value = fecRep;
        OracleParameters[22].Value = modoRep;
        OracleParameters[23].Value = fecCtaCero;
        OracleParameters[24].Value = garantia;
        OracleParameters[25].Value = credMax;
        OracleParameters[26].Value = saldoAct;
        OracleParameters[27].Value = limCred;
        OracleParameters[28].Value = saldoVenc;
        OracleParameters[29].Value = pagosVenc;
        OracleParameters[30].Value = formaPago;
        OracleParameters[31].Value = histPago;
        OracleParameters[32].Value = fecRecHistPago;
        OracleParameters[33].Value = fecAntHistPago;
        OracleParameters[34].Value = cveObs;
        OracleParameters[35].Value = totalPagos;
        OracleParameters[36].Value = totalPagosMOP02;
        OracleParameters[37].Value = totalPagosMOP03;
        OracleParameters[38].Value = totalPagosMOP04;
        OracleParameters[39].Value = totalPagosMOP05;
        OracleParameters[40].Value = impSaldoMora;
        OracleParameters[41].Value = fecSaldoMora;
        OracleParameters[42].Value = MOPHistorico;
        OracleParameters[43].Value = fecRestruc;

        OracleParameters[44].Value = anio1;
        OracleParameters[45].Value = anio2;
        OracleParameters[46].Value = anio3;
        OracleParameters[47].Value = mes1;
        OracleParameters[48].Value = mes2;
        OracleParameters[49].Value = mes3;
        OracleParameters[50].Value = segMes1;
        OracleParameters[51].Value = segMes2;
        OracleParameters[52].Value = segMes3;

        OracleParameters[53].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegDireccion(string empresa, string instCred, string acred, string dir1, string dir2, string colonia, string municipio, 
                                                    string ciudad, string estado, string codPostal, string fecResid, string telefono, string ext, 
                                                    string fax, string tipoDom, string indEspDom, string fecRepDir)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2), 
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pDIR1", OracleDbType.Varchar2),
                                               new OracleParameter("pDIR2", OracleDbType.Varchar2),
                                               new OracleParameter("pCOLONIA", OracleDbType.Varchar2),
                                               new OracleParameter("pMUNIC", OracleDbType.Varchar2),
                                               new OracleParameter("pCIUDAD", OracleDbType.Varchar2),
                                               new OracleParameter("pESTADO", OracleDbType.Varchar2),
                                               new OracleParameter("pCODPOSTAL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECRESID", OracleDbType.Varchar2),
                                               new OracleParameter("pTELEFONO", OracleDbType.Varchar2), 
                                               new OracleParameter("pEXT", OracleDbType.Varchar2),
                                               new OracleParameter("pFAX", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPODOM", OracleDbType.Varchar2),
                                               new OracleParameter("pINDESPDOM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECREPDIR", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = dir1;
        OracleParameters[4].Value = dir2;
        OracleParameters[5].Value = colonia;
        OracleParameters[6].Value = municipio;
        OracleParameters[7].Value = ciudad;
        OracleParameters[8].Value = estado;
        OracleParameters[9].Value = codPostal;
        OracleParameters[10].Value = fecResid;
        OracleParameters[11].Value = telefono;
        OracleParameters[12].Value = ext;
        OracleParameters[13].Value = fax;
        OracleParameters[14].Value = tipoDom;
        OracleParameters[15].Value = indEspDom;
        OracleParameters[16].Value = fecRepDir;
        OracleParameters[17].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegMensaje(string empresa, string instCred, string acred, string tipoMens, string leyenda)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPOMENS", OracleDbType.Varchar2),
                                               new OracleParameter("pLEYENDA", OracleDbType.Varchar2),
                                               
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = tipoMens;
        OracleParameters[4].Value = leyenda;
        OracleParameters[5].Direction = ParameterDirection.Output;
        
        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegNombre(string empresa, string instCred, string acred, string primape, string segape,
                                                 string opcape, string nombre1, string nombre2, string fecNac,
                                                 string rfc, string curp, string prefPers, string subfijo, string nac,
                                                 string resid, string licencia, string edoCivil, string sexo,
                                                 string cedula, string ife, string impOtroPai, string otroPai,
                                                 int depend, string edadDepend, string fecInfoDepend, string fecDefunc)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pPRIMAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pOPCAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMBRE1", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMBRE2", OracleDbType.Varchar2),
                                               new OracleParameter("pNACIMIENTO", OracleDbType.Varchar2),
                                               new OracleParameter("pRFC", OracleDbType.Varchar2),
                                               new OracleParameter("pCURP", OracleDbType.Varchar2),
                                               new OracleParameter("pPREFPERS", OracleDbType.Varchar2),
                                               new OracleParameter("pSUBFIJO", OracleDbType.Varchar2), 
                                               new OracleParameter("pNAC", OracleDbType.Varchar2),
                                               new OracleParameter("pRESID", OracleDbType.Varchar2),
                                               new OracleParameter("pLICENCIA", OracleDbType.Varchar2),
                                               new OracleParameter("pEDOCIVIL", OracleDbType.Varchar2),
                                               new OracleParameter("pSEXO", OracleDbType.Varchar2),
                                               new OracleParameter("pCEDULA", OracleDbType.Varchar2),
                                               new OracleParameter("pIFE", OracleDbType.Varchar2),
                                               new OracleParameter("pIMPOTROPAI", OracleDbType.Varchar2),
                                               new OracleParameter("pOTROPAI", OracleDbType.Varchar2),
                                               new OracleParameter("pDEPEND", OracleDbType.Int32),
                                               new OracleParameter("pEDADDEPEND", OracleDbType.Varchar2),
                                               new OracleParameter("pFECINFODEPEND", OracleDbType.Varchar2),
                                               new OracleParameter("pFECDEFUNC", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = primape;
        OracleParameters[4].Value = segape;
        OracleParameters[5].Value = opcape;
        OracleParameters[6].Value = nombre1;
        OracleParameters[7].Value = nombre2;
        OracleParameters[8].Value = fecNac;
        OracleParameters[9].Value = rfc;
        OracleParameters[10].Value = curp;
        OracleParameters[11].Value = prefPers;
        OracleParameters[12].Value = subfijo;
        OracleParameters[13].Value = nac;
        OracleParameters[14].Value = resid;
        OracleParameters[15].Value = licencia;
        OracleParameters[16].Value = edoCivil;
        OracleParameters[17].Value = sexo;
        OracleParameters[18].Value = cedula;
        OracleParameters[19].Value = ife;
        OracleParameters[20].Value = impOtroPai;
        OracleParameters[21].Value = otroPai;
        OracleParameters[22].Value = depend;
        OracleParameters[23].Value = edadDepend;
        OracleParameters[24].Value = fecInfoDepend;
        OracleParameters[25].Value = fecDefunc;
        OracleParameters[26].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegResumen(string empresa, string instCred, string acred, string fecRegBuro, int numMOP07, int numMOP06, 
                                                  int numMOP05, int numMOP04, int numMOP03, int numMOP02, int numMOP01, int numMOP00, 
                                                  int numMOPUR, int numCtas, int numCtasFijos, int numCtasRev, int numCtasCer, int numCtasNeg, 
                                                  int numCtasMOP, int numCtasDisp, int numSolic, string indNvaDir, string mensaje,
                                                  string indExistDec, string cveMoneda, decimal totCredMaxRev, decimal totLimCredRev,
                                                  decimal totSdoActRev, decimal totSdoVencRev, decimal totPagosRev, int porcLimCredRev,
                                                  decimal totCredMaxFijos, decimal totSdoActFijos, decimal totSdoVencFijos, decimal impTotPagFijos,
                                                  int numMOP96, int numMOP97, int numMOP99, string fecCtaAnt, string fecCtaRec, int numTotSolicRep,
                                                  string fecRecRep, int numTotCtasCob, string fecCtaRecCob, int numTotSolicCob, string fecSolicCob)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECREGBURO", OracleDbType.Varchar2),
                                               new OracleParameter("pNUMMOP07", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP06", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP05", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP04", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP03", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP02", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP01", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP00", OracleDbType.Int32), 
                                               new OracleParameter("pNUMMOPUR", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTAS", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASFIJOS", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASREV", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASCER", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASNEG", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASMOP", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASDISP", OracleDbType.Int32),
                                               new OracleParameter("pNUMSOLIC", OracleDbType.Int32),
                                               new OracleParameter("pINDNVADIR", OracleDbType.Varchar2),
                                               new OracleParameter("pMENSAJE", OracleDbType.Varchar2),
                                               new OracleParameter("pINDEXISTDEC", OracleDbType.Varchar2),
                                               new OracleParameter("pCVEMONEDA", OracleDbType.Varchar2),
                                               new OracleParameter("pTOTCREDMAXREV", OracleDbType.Decimal),
                                               new OracleParameter("pTOTLIMCREDREV", OracleDbType.Decimal),
                                               new OracleParameter("pTOTSDOACTREV", OracleDbType.Decimal),
                                               new OracleParameter("pTOTSDOVENCREV", OracleDbType.Decimal),
                                               new OracleParameter("pTOTPAGREV", OracleDbType.Decimal),
                                               new OracleParameter("pPORCLIMCREDREV", OracleDbType.Int32),
                                               new OracleParameter("pTOTCREDMAXFIJOS", OracleDbType.Decimal),
                                               new OracleParameter("pTOTSDOACTFIJOS", OracleDbType.Decimal),
                                               new OracleParameter("pTOTSDOVENCFIJOS", OracleDbType.Decimal),
                                               new OracleParameter("pIMPTOTPAGFIJOS", OracleDbType.Decimal),
                                               new OracleParameter("pNUMMOP96", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP97", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP99", OracleDbType.Int32),
                                               new OracleParameter("pFECCTAANT", OracleDbType.Varchar2),
                                               new OracleParameter("pFECCTAREC", OracleDbType.Varchar2),
                                               new OracleParameter("pNUMTOTSOLICREP", OracleDbType.Int32),
                                               new OracleParameter("pFECRECREP", OracleDbType.Varchar2),
                                               new OracleParameter("pNUMTOTCTASCOB", OracleDbType.Int32),
                                               new OracleParameter("pFECCTARECCOB", OracleDbType.Varchar2),
                                               new OracleParameter("pNUMTOTSOLICCOB", OracleDbType.Int32),
                                               new OracleParameter("pFECSOLICCOB", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = fecRegBuro;
        OracleParameters[4].Value = numMOP07;
        OracleParameters[5].Value = numMOP06;
        OracleParameters[6].Value = numMOP05;
        OracleParameters[7].Value = numMOP04;
        OracleParameters[8].Value = numMOP03;
        OracleParameters[9].Value = numMOP02;
        OracleParameters[10].Value = numMOP01;
        OracleParameters[11].Value = numMOP00;
        OracleParameters[12].Value = numMOPUR;
        OracleParameters[13].Value = numCtas;
        OracleParameters[14].Value = numCtasFijos;
        OracleParameters[15].Value = numCtasRev;
        OracleParameters[16].Value = numCtasCer;
        OracleParameters[17].Value = numCtasNeg;
        OracleParameters[18].Value = numCtasMOP;
        OracleParameters[19].Value = numCtasDisp;
        OracleParameters[20].Value = numSolic;
        OracleParameters[21].Value = indNvaDir;
        OracleParameters[22].Value = mensaje;
        OracleParameters[23].Value = indExistDec;
        OracleParameters[24].Value = cveMoneda;
        OracleParameters[25].Value = totCredMaxRev;
        OracleParameters[26].Value = totLimCredRev;
        OracleParameters[27].Value = totSdoActRev;
        OracleParameters[28].Value = totSdoVencRev;
        OracleParameters[29].Value = totPagosRev;
        OracleParameters[30].Value = porcLimCredRev;
        OracleParameters[31].Value = totCredMaxFijos;
        OracleParameters[32].Value = totSdoActFijos;
        OracleParameters[33].Value = totSdoVencFijos;
        OracleParameters[34].Value = impTotPagFijos;
        OracleParameters[35].Value = numMOP96;
        OracleParameters[36].Value = numMOP97;
        OracleParameters[37].Value = numMOP99;
        OracleParameters[38].Value = fecCtaAnt;
        OracleParameters[39].Value = fecCtaRec;
        OracleParameters[40].Value = numTotSolicRep;
        OracleParameters[41].Value = fecRecRep;
        OracleParameters[42].Value = numTotCtasCob;
        OracleParameters[43].Value = fecCtaRecCob;
        OracleParameters[44].Value = numTotSolicCob;
        OracleParameters[45].Value = fecSolicCob;
        OracleParameters[46].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAnalisisCobranza(string empresa, DateTime fecha, int tipoCart, string usuario,
                                                    string coord, string asesor, string supervisor)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAHASTA", OracleDbType.Date),
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),                                        
                                               new OracleParameter("vSUPERVISOR", OracleDbType.Varchar2),
                                               new OracleParameter("vTIPOCART", OracleDbType.Varchar2) };

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = coord;
        OracleParameters[2].Value = asesor;
        OracleParameters[3].Value = fecha;
        OracleParameters[4].Value = usuario;
        OracleParameters[5].Value = supervisor;
        OracleParameters[6].Value = tipoCart;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAsignaFondeo(string empresa, string orgFond, string lineaCred, string disp,
                                                int tipo, string info, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGORF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLC", OracleDbType.Varchar2),
                                               new OracleParameter("prmDISP", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCADENA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = orgFond;
        OracleParameters[2].Value = lineaCred;
        OracleParameters[3].Value = disp;
        OracleParameters[4].Value = tipo;
        OracleParameters[5].Value = info;
        OracleParameters[6].Value = usuario;
        OracleParameters[7].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAsignaFondeoArchivo(string empresa, string[] orgFond, string[] lineaCred, string[] disp,
                                                       string[] fecSdo, string[] grupo, string[] ciclo, string[] acred, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGORF", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGLC", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGDISP", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_FECSDO", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[1].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[2].CollectionType = OracleCollectionType.PLSQLAssociativeArray; 
        OracleParameters[3].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[4].CollectionType = OracleCollectionType.PLSQLAssociativeArray; 
        OracleParameters[5].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[6].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[7].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = orgFond;
        OracleParameters[2].Value = lineaCred;
        OracleParameters[3].Value = disp;
        OracleParameters[4].Value = fecSdo;
        OracleParameters[5].Value = grupo;
        OracleParameters[6].Value = ciclo;
        OracleParameters[7].Value = acred;
        OracleParameters[8].Value = usuario;
        OracleParameters[9].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsBajaAcred(string empresa, DateTime fecha, string causa, string acred, string grupo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCAUSA", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("pRES", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = causa;
        OracleParameters[3].Value = acred;
        OracleParameters[4].Value = grupo;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsBandas(string empresa, DateTime fecha, int tipoCart, string usuario, string region,
                                           string coord, string asesor)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAPAGOS", OracleDbType.Date),
                                               new OracleParameter("vREGION", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2), 
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vTIPOCAR", OracleDbType.Int32)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = region;
        OracleParameters[3].Value = coord;
        OracleParameters[4].Value = asesor;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Value = tipoCart;

        return OracleParameters;
    }

    public OracleParameter[] ParamsCierreAcred(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmCDGEM", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCDGPE", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;

        return OracleParameters;
    }

    public OracleParameter[] ParamsCierreAsignaFondeo(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsCifrasControl(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsConciliacionGL(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;

        return OracleParameters;
    }

    public OracleParameter[] ParamsConciliacionPagos(string empresa, DateTime fecha, string coord, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2)};


        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = coord;
        OracleParameters[3].Value = usuario;

        return OracleParameters;
    }

    public OracleParameter[] ParamsChqImp(string empresa, string fechaIni, string fechaFin, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHAINI", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHAFIN", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fechaIni;
        OracleParameters[2].Value = fechaFin;
        OracleParameters[3].Value = usuario;
        
        return OracleParameters;
    }

    public OracleParameter[] ParamsCodigoAcred(string empresa)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Direction = ParameterDirection.Output;
        
        return OracleParameters;
    }

    public OracleParameter[] ParamsControlSecuencia(string empresa, string cuenta, string usuario, string fecha, string tipo, string info)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPO", OracleDbType.Varchar2),
                                               new OracleParameter("pINFO", OracleDbType.Varchar2),
                                               new OracleParameter("pSEC", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cuenta;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Value = fecha;
        OracleParameters[4].Value = tipo;
        OracleParameters[5].Value = info;
        OracleParameters[6].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsDevGarantia(string empresa, string devolucion, string grupo, string clns, string refer, 
                                               int secPago, string fecha, decimal monto, string cuenta, string cheque, 
                                               string codAcred, string acred, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOMOV", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmREFER", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmSECPAGO", OracleDbType.Int32),
                                               new OracleParameter("prmMONTO", OracleDbType.Decimal),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmCHEQUE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMENSAJE", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = devolucion;
        OracleParameters[2].Value = grupo;
        OracleParameters[3].Value = refer;
        OracleParameters[4].Value = clns;
        OracleParameters[5].Value = secPago;
        OracleParameters[6].Value = monto;
        OracleParameters[7].Value = cuenta;
        OracleParameters[8].Value = fecha;
        OracleParameters[9].Value = codAcred;
        OracleParameters[10].Value = acred;
        OracleParameters[11].Value = cheque;
        OracleParameters[12].Value = usuario;    
        OracleParameters[13].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsElimAcred(string empresa, DateTime fecha, string acred, string grupo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("pRES", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = grupo;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsElimGrupo(string empresa, string grupo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmGRUPO", OracleDbType.Varchar2),
                                               new OracleParameter("prmRES", OracleDbType.Varchar2, 500)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsElimProdCred(string empresa, string tipoProd, string prodCred)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTPC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPCR", OracleDbType.Varchar2),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 500)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = tipoProd;
        OracleParameters[2].Value = prodCred;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsElimSolic(string empresa, string grupo, string ciclo, string clns, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmUSER", OracleDbType.Varchar2), 
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 500)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = clns;
        OracleParameters[3].Value = ciclo;
        OracleParameters[4].Value = usuario;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsImpDocumento(string empresa, string cdgclns, string ciclo, string clns, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 500)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = clns;
        OracleParameters[4].Value = usuario;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsImpDocumento(string empresa, string cdgclns, string ciclo, string clns, string tipoProd, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTPC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 500)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = clns;
        OracleParameters[4].Value = tipoProd;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsInfoGrupo(string empresa, string grupo, string ciclo, string clns)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2) };
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = clns;

        return OracleParameters;
    }

    public OracleParameter[] ParamsInfoFondeo(string empresa, int tipo, string orgFond, string lineaCred, string disp,
                                              decimal importe, decimal montoMax, string fecIni, string fecFin, string sexo,
                                              string region, string coord, string entFed, string munic, string localidad, 
                                              string usuario, string fecSaldo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGORF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLC", OracleDbType.Varchar2),
                                               new OracleParameter("prmDISP", OracleDbType.Varchar2),
                                               new OracleParameter("prmIMPORTE", OracleDbType.Decimal),
                                               new OracleParameter("prmMONTOMAX", OracleDbType.Decimal),
                                               new OracleParameter("prmFECHAINI", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHAFIN", OracleDbType.Varchar2),
                                               new OracleParameter("prmSEXO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGRG", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECSDO", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 5000)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = orgFond;
        OracleParameters[2].Value = lineaCred;
        OracleParameters[3].Value = disp;
        OracleParameters[4].Value = importe;
        OracleParameters[5].Value = montoMax;
        OracleParameters[6].Value = fecIni;
        OracleParameters[7].Value = fecFin;
        OracleParameters[8].Value = sexo;
        OracleParameters[9].Value = region;
        OracleParameters[10].Value = coord;
        OracleParameters[11].Value = entFed;
        OracleParameters[12].Value = munic;
        OracleParameters[13].Value = localidad;
        OracleParameters[14].Value = tipo;
        OracleParameters[15].Value = usuario;
        OracleParameters[16].Value = fecSaldo;
        OracleParameters[17].Direction = ParameterDirection.Output;

        return OracleParameters;
    }


    public OracleParameter[] ParamsLimpiaMascarilla()
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsMarcaAcredArchivo(string empresa, string[] curp, string[] causa, string usuario, int tipo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CURP", OracleDbType.Varchar2), 
                                               new OracleParameter("prmT_CAUSA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 500)};
        
        OracleParameters[1].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[2].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = curp;
        OracleParameters[2].Value = causa;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Value = tipo;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }


    public OracleParameter[] ParamsModHorario(string empresa, string cdgclns, string clns, string ciclo, int diaJunta, string horario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmDIAJUNTA", OracleDbType.Int32),
                                               new OracleParameter("prmHORARIO", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 5000) };
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = clns;
        OracleParameters[3].Value = ciclo;
        OracleParameters[4].Value = diaJunta;
        OracleParameters[5].Value = horario;
        OracleParameters[6].Direction = ParameterDirection.Output;

        return OracleParameters;
    }
    
    public OracleParameter[] ParamsMora(string empresa, DateTime fecha, int nivel, int tipoCart, string usuario, string region,
                                        string sucursal, string coord, string asesor)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAHASTA", OracleDbType.Date),
                                               new OracleParameter("vNIVEL", OracleDbType.Int32),
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vREGION", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vCOORD", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2), 
                                               new OracleParameter("vTIPOCAR", OracleDbType.Int32) };

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = nivel;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Value = region;
        OracleParameters[5].Value = sucursal;
        OracleParameters[6].Value = coord;
        OracleParameters[7].Value = asesor;
        OracleParameters[8].Value = tipoCart;

        return OracleParameters;
    }

    public OracleParameter[] ParamsMoraMod(string empresa, DateTime fecha, int nivel, int cartVig, int cartVenc, int cartRest, int cartCast, string usuario, 
                                           string region, string sucursal, string coord, string asesor)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAHASTA", OracleDbType.Date),
                                               new OracleParameter("vNIVEL", OracleDbType.Int32),
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vREGION", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vCOORD", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2), 
                                               new OracleParameter("vCARTVIG", OracleDbType.Int32),
                                               new OracleParameter("vCARTVENC", OracleDbType.Int32),
                                               new OracleParameter("vCARTREST", OracleDbType.Int32),
                                               new OracleParameter("vCARTCAST", OracleDbType.Int32)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = nivel;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Value = region;
        OracleParameters[5].Value = sucursal;
        OracleParameters[6].Value = coord;
        OracleParameters[7].Value = asesor;
        OracleParameters[8].Value = cartVig;
        OracleParameters[9].Value = cartVenc;
        OracleParameters[10].Value = cartRest;
        OracleParameters[11].Value = cartCast;

        return OracleParameters;
    }

    public OracleParameter[] ParamsNvoAcred(string empresa)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsNvoCiclo(string empresa, string cdgclns, string clns)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCICLO", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = clns;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsPagos(string empresa, string grupo, string tipoGrupo, string cuenta, DateTime fecha, decimal monto, string usuario, string sucursal, string tipo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmFDEPOSITO", OracleDbType.Date),
                                               new OracleParameter("prmCANTIDAD", OracleDbType.Decimal),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Varchar2) };
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = tipoGrupo;
        OracleParameters[3].Value = cuenta;
        OracleParameters[4].Value = fecha;
        OracleParameters[5].Value = monto;
        OracleParameters[6].Value = usuario;
        OracleParameters[7].Value = sucursal;
        OracleParameters[8].Value = tipo;

        return OracleParameters;
    }

    public OracleParameter[] ParamsPagosNoRecibidosDia(string empresa, DateTime fecha, int tipoCart, string usuario, string region,
                                                       string coord, string asesor)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAHASTA", OracleDbType.Date),
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vREGION", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("vTIPOCAR", OracleDbType.Int32) };
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Value = region;
        OracleParameters[4].Value = coord;
        OracleParameters[5].Value = asesor;
        OracleParameters[6].Value = tipoCart;

        return OracleParameters;
    }

    public OracleParameter[] ParamsPrestamos(string empresa, string fecIniDesde, string fecIniHasta, string usuario, string region,
                                             string sucursal, string coord, string asesor, string fecPagos, int cartVig, int cartVenc, int cartRest,
                                             int cartCast, int sitSaldo, int sitLiq, int sitCart, int sitTes, int sitDev, int ciclos, string fecFinDesde,
                                             string fecFinHasta)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINIDESDE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINIHASTA", OracleDbType.Varchar2),
                                               new OracleParameter("prmUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmREGION", OracleDbType.Varchar2),
                                               new OracleParameter("prmSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("prmCOORD", OracleDbType.Varchar2),
                                               new OracleParameter("prmASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECPAGOS", OracleDbType.Varchar2),
                                               new OracleParameter("vCARTVIG", OracleDbType.Int32),
                                               new OracleParameter("vCARTVENC", OracleDbType.Int32),
                                               new OracleParameter("vCARTREST", OracleDbType.Int32),
                                               new OracleParameter("vCARTCAST", OracleDbType.Int32),
                                               new OracleParameter("prmSITSALDO", OracleDbType.Int32),
                                               new OracleParameter("prmSITLIQ", OracleDbType.Int32),
                                               new OracleParameter("prmSITCART", OracleDbType.Int32),
                                               new OracleParameter("prmSITTES", OracleDbType.Int32),
                                               new OracleParameter("prmSITDEV", OracleDbType.Int32),
                                               new OracleParameter("prmCICLOS", OracleDbType.Int32),
                                               new OracleParameter("prmFECFINDESDE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECFINHASTA", OracleDbType.Varchar2)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecIniDesde;
        OracleParameters[2].Value = fecIniHasta;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Value = region;
        OracleParameters[5].Value = sucursal;
        OracleParameters[6].Value = coord;
        OracleParameters[7].Value = asesor;
        OracleParameters[8].Value = fecPagos;
        OracleParameters[9].Value = cartVig;
        OracleParameters[10].Value = cartVenc;
        OracleParameters[11].Value = cartRest;
        OracleParameters[12].Value = cartCast;
        OracleParameters[13].Value = sitSaldo;
        OracleParameters[14].Value = sitLiq;
        OracleParameters[15].Value = sitCart;
        OracleParameters[16].Value = sitTes;
        OracleParameters[17].Value = sitDev;
        OracleParameters[18].Value = ciclos;
        OracleParameters[19].Value = fecFinDesde;
        OracleParameters[20].Value = fecFinHasta;

        return OracleParameters;
    }

    public OracleParameter[] ParamsProcesaAlerta(string empresa, string tipo, string sec, string dictamen, string justifica,
                                                 string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Varchar2),
                                               new OracleParameter("prmSEC", OracleDbType.Varchar2),
                                               new OracleParameter("prmDICTAMEN", OracleDbType.Varchar2),
                                               new OracleParameter("prmJUSTIFICA", OracleDbType.Clob),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = tipo;
        OracleParameters[2].Value = sec;
        OracleParameters[3].Value = dictamen;
        OracleParameters[4].Value = justifica;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsRegistroAjuste(string empresa, string cdgclns, string ciclo, string clns, string fecha, decimal capital, 
                                                  decimal interes, string justifica, string observaciones, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCAPITAL", OracleDbType.Decimal),
                                               new OracleParameter("prmINTERES", OracleDbType.Decimal),
                                               new OracleParameter("prmJUSTIFICA", OracleDbType.Varchar2),
                                               new OracleParameter("prmOBSERV", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = clns;
        OracleParameters[4].Value = fecha;
        OracleParameters[5].Value = capital;
        OracleParameters[6].Value = interes;
        OracleParameters[7].Value = justifica;
        OracleParameters[8].Value = observaciones;
        OracleParameters[9].Value = usuario;
        OracleParameters[10].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsRegAlInusual(string empresa, string fecIni, string fecFin, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINI", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECFIN", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecIni;
        OracleParameters[2].Value = fecFin;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsRegOpPreocupante(string empresa, string descipcion)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmDESC", OracleDbType.Clob),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = descipcion;
        OracleParameters[2].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsRegAlRelevante(string empresa, string anio, int periodo, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmANIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmPERIODO", OracleDbType.Int32),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = anio;
        OracleParameters[2].Value = periodo;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsRespChequeras(string empresa, string cuenta, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cuenta;
        OracleParameters[2].Value = fecha;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsSituacionGrupo(string empresa, string grupo)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmGRUPO", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsSituacionSolic(string empresa, string grupo/*, string clns*/)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmGRUPO", OracleDbType.Varchar2),
                                                 //new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        //OracleParameters[2].Value = clns;
        OracleParameters[2].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsSolicitudes(string empresa, string fecIniDesde, string fecIniHasta, string usuario, string region,
                                               string coord, string asesor, int sitSolic, int sitCart, int sitRech)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINIDESDE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINIHASTA", OracleDbType.Varchar2),
                                               new OracleParameter("prmUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmREGION", OracleDbType.Varchar2),
                                               new OracleParameter("prmSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("prmASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("prmSITSOLIC", OracleDbType.Int32),
                                               new OracleParameter("prmSITCART", OracleDbType.Int32),
                                               new OracleParameter("prmSITRECH", OracleDbType.Int32)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecIniDesde;
        OracleParameters[2].Value = fecIniHasta;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Value = region;
        OracleParameters[5].Value = coord;
        OracleParameters[6].Value = asesor;
        OracleParameters[7].Value = sitSolic;
        OracleParameters[8].Value = sitCart;
        OracleParameters[9].Value = sitRech;
      
        return OracleParameters;
    }

    public OracleParameter[] ParamsTasaReal(string empresa, string mes, string anio, string usuario)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmMES", OracleDbType.Varchar2),
                                                 new OracleParameter("prmANIO", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCDGPE", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = mes;
        OracleParameters[2].Value = anio;
        OracleParameters[3].Value = usuario;

        return OracleParameters;
    }

    public OracleParameter[] ParamsValidaPagosGrals(string empresa, decimal monto, DateTime fecha, string cuenta)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmCDGEM", OracleDbType.Varchar2),  
                                                 new OracleParameter("prmMONTO", OracleDbType.Decimal),   
                                                 new OracleParameter("prmFECHA", OracleDbType.Date),
                                                 new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,1000)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = monto;
        OracleParameters[2].Value = fecha;
        OracleParameters[3].Value = cuenta;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsValidaRangoCheques(string empresa, string coord, string cuenta, string chqFin)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmCDGEM", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCHQFIN", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = coord;
        OracleParameters[2].Value = cuenta;
        OracleParameters[3].Value = chqFin;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsValidaSituacionAcred(string empresa, string acred, string clns, string usuario)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmCDGEM", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmCDGCL", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = acred;
        OracleParameters[2].Value = clns;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsValidaSituacionInicialPrn(string empresa, string grupo, string ciclo)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmCDGEM", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmCDGNS", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    #endregion

}
