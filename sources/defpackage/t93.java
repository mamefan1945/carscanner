package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t93 extends vj3 {
    private static final t93 zzb;

    static {
        t93 t93Var = new t93();
        zzb = t93Var;
        vj3.l(t93.class, t93Var);
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0000", null);
        }
        if (i2 == 3) {
            return new t93();
        }
        if (i2 == 4) {
            return new i83(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
