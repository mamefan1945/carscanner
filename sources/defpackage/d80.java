package defpackage;

import com.google.crypto.tink.shaded.protobuf.p1;
import com.google.crypto.tink.shaded.protobuf.r1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class d80 {
    public static final r1 a = new r1();
    public static final p1 b;

    static {
        ee1 ee1Var = ee1.c;
        p1 p1Var = null;
        try {
            p1Var = (p1) Class.forName("com.google.crypto.tink.shaded.protobuf.ExtensionSchemaFull").getDeclaredConstructor(null).newInstance(null);
        } catch (Exception unused) {
        }
        b = p1Var;
    }
}
