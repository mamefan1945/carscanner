package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class t61 {
    public static final s61 a;
    public static final s61 b;

    static {
        ee1 ee1Var = ee1.c;
        s61 s61Var = null;
        try {
            s61Var = (s61) Class.forName("com.google.crypto.tink.shaded.protobuf.NewInstanceSchemaFull").getDeclaredConstructor(null).newInstance(null);
        } catch (Exception unused) {
        }
        a = s61Var;
        b = new s61();
    }
}
