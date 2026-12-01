package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class uj3 implements Cloneable {
    public final vj3 a;
    protected vj3 zza;

    public uj3(vj3 vj3Var) {
        this.a = vj3Var;
        if (vj3Var.e()) {
            jj1.h("Default instance must be immutable.");
            throw null;
        }
        this.zza = (vj3) vj3Var.f(4);
    }

    public final vj3 a() {
        boolean zE = this.zza.e();
        vj3 vj3Var = this.zza;
        if (zE) {
            vj3Var.j();
            vj3Var = this.zza;
        }
        vj3Var.getClass();
        boolean zE2 = true;
        byte bByteValue = ((Byte) vj3Var.f(1)).byteValue();
        if (bByteValue != 1) {
            if (bByteValue == 0) {
                zE2 = false;
            } else {
                zE2 = sk3.c.a(vj3Var.getClass()).e(vj3Var);
                vj3Var.f(2);
            }
        }
        if (zE2) {
            return vj3Var;
        }
        throw new tp("Message was missing required fields.  (Lite runtime could not determine which fields were missing).");
    }

    public final void b() {
        if (this.zza.e()) {
            return;
        }
        vj3 vj3Var = (vj3) this.a.f(4);
        sk3.c.a(vj3Var.getClass()).c(vj3Var, this.zza);
        this.zza = vj3Var;
    }

    public final Object clone() {
        uj3 uj3Var = (uj3) this.a.f(5);
        boolean zE = this.zza.e();
        vj3 vj3Var = this.zza;
        if (zE) {
            vj3Var.j();
            vj3Var = this.zza;
        }
        uj3Var.zza = vj3Var;
        return uj3Var;
    }
}
