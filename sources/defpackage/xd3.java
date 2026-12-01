package defpackage;

import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xd3 extends ra3 {
    private static final xd3 zzb;
    private int zzd;
    private int zze = 0;
    private Object zzf;
    private int zzg;
    private ke3 zzh;
    private int zzi;

    static {
        xd3 xd3Var = new xd3();
        zzb = xd3Var;
        ra3.p(xd3.class, xd3Var);
    }

    public static /* synthetic */ void q(xd3 xd3Var, ke3 ke3Var) {
        xd3Var.zzh = ke3Var;
        xd3Var.zzd |= 2;
    }

    public static /* synthetic */ void r(xd3 xd3Var, af3 af3Var) {
        xd3Var.zzf = af3Var;
        xd3Var.zze = 4;
    }

    public static /* synthetic */ void s(xd3 xd3Var, jf3 jf3Var) {
        xd3Var.zzf = jf3Var;
        xd3Var.zze = 7;
    }

    public static /* synthetic */ void t(xd3 xd3Var, wf3 wf3Var) {
        xd3Var.zzf = wf3Var;
        xd3Var.zze = 6;
    }

    public static /* synthetic */ void u(xd3 xd3Var, int i) {
        xd3Var.zzg = i - 1;
        xd3Var.zzd |= 1;
    }

    public static ud3 v() {
        return (ud3) zzb.i();
    }

    public static xd3 w(byte[] bArr, n93 n93Var) throws jb3 {
        ra3 ra3Var = zzb;
        int length = bArr.length;
        if (length != 0) {
            ra3 ra3VarL = ra3Var.l();
            try {
                sc3 sc3VarA = nc3.c.a(ra3VarL.getClass());
                sc3VarA.h(ra3VarL, bArr, 0, length, new j63(n93Var));
                sc3VarA.b(ra3VarL);
                ra3Var = ra3VarL;
            } catch (id3 e) {
                ui2.e(e.getMessage());
                return null;
            } catch (jb3 e2) {
                throw e2;
            } catch (IOException e3) {
                if (e3.getCause() instanceof jb3) {
                    throw ((jb3) e3.getCause());
                }
                throw new jb3(e3.getMessage(), e3);
            } catch (IndexOutOfBoundsException unused) {
                ui2.e("While parsing a protocol message, the input ended unexpectedly in the middle of a field.  This could mean either that the input has been truncated or that an embedded message misreported its own length.");
                return null;
            }
        }
        if (ra3Var == null || ra3.g(ra3Var, true)) {
            return (xd3) ra3Var;
        }
        ui2.e(new id3().getMessage());
        return null;
    }

    public static void y(xd3 xd3Var, oe3 oe3Var) {
        xd3Var.zzi = oe3Var.a;
        xd3Var.zzd |= 4;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0006\u0001\u0001\u0001\u0007\u0006\u0000\u0000\u0000\u0001᠌\u0000\u0002ဉ\u0001\u0004<\u0000\u0005᠌\u0002\u0006<\u0000\u0007<\u0000", new Object[]{"zzf", "zze", "zzd", "zzg", q53.c, "zzh", af3.class, "zzi", q53.e, wf3.class, jf3.class});
        }
        if (i2 == 3) {
            return new xd3();
        }
        if (i2 == 4) {
            return new ud3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }

    public final jf3 x() {
        return this.zze == 7 ? (jf3) this.zzf : jf3.q();
    }
}
