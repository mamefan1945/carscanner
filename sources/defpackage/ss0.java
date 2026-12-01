package defpackage;

import com.google.crypto.tink.shaded.protobuf.m2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ss0 {
    public static final rs0 a;
    public static final m2 b;

    static {
        ee1 ee1Var = ee1.c;
        rs0 rs0Var = null;
        try {
            rs0Var = (rs0) Class.forName("com.google.crypto.tink.shaded.protobuf.ListFieldSchemaFull").getDeclaredConstructor(null).newInstance(null);
        } catch (Exception unused) {
        }
        a = rs0Var;
        b = new m2();
    }
}
