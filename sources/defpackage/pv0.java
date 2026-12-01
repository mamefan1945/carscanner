package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class pv0 {
    public static final ov0 a;
    public static final ov0 b;

    static {
        ee1 ee1Var = ee1.c;
        ov0 ov0Var = null;
        try {
            ov0Var = (ov0) Class.forName("com.google.crypto.tink.shaded.protobuf.MapFieldSchemaFull").getDeclaredConstructor(null).newInstance(null);
        } catch (Exception unused) {
        }
        a = ov0Var;
        b = new ov0();
    }
}
