package defpackage;

import com.google.crypto.tink.shaded.protobuf.GeneratedMessageLite;
import com.google.crypto.tink.shaded.protobuf.Internal;
import com.google.crypto.tink.shaded.protobuf.d3;
import com.google.crypto.tink.shaded.protobuf.p1;
import com.google.crypto.tink.shaded.protobuf.q3;
import com.google.crypto.tink.shaded.protobuf.t2;
import com.google.crypto.tink.shaded.protobuf.u2;
import java.util.concurrent.ConcurrentHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ee1 {
    public static final ee1 c = new ee1();
    public final ConcurrentHashMap b = new ConcurrentHashMap();
    public final gv0 a = new gv0((byte) 0);

    public final br1 a(Class cls) {
        p1 p1Var;
        br1 br1VarB;
        Class cls2;
        Internal.a(cls, "messageType");
        ConcurrentHashMap concurrentHashMap = this.b;
        br1 br1Var = (br1) concurrentHashMap.get(cls);
        if (br1Var != null) {
            return br1Var;
        }
        Class cls3 = d3.a;
        if (!GeneratedMessageLite.class.isAssignableFrom(cls) && (cls2 = d3.a) != null && !cls2.isAssignableFrom(cls)) {
            jj1.h("Message classes must extend GeneratedMessage or GeneratedMessageLite");
            return null;
        }
        wi1 wi1VarA = ((fv0) this.a.b).a(cls);
        if ((wi1VarA.d & 2) == 2) {
            if (GeneratedMessageLite.class.isAssignableFrom(cls)) {
                br1VarB = new u2(d3.c, d80.a, wi1VarA.a);
            } else {
                q3 q3Var = d3.b;
                p1 p1Var2 = d80.b;
                if (p1Var2 == null) {
                    my1.k("Protobuf runtime is not correctly loaded.");
                    return null;
                }
                br1VarB = new u2(q3Var, p1Var2, wi1VarA.a);
            }
        } else if (GeneratedMessageLite.class.isAssignableFrom(cls)) {
            br1VarB = t2.B(wi1VarA, t61.b, ss0.b, d3.c, ev0.a[wi1VarA.a().ordinal()] != 1 ? d80.a : null, pv0.b);
        } else {
            s61 s61Var = t61.a;
            rs0 rs0Var = ss0.a;
            q3 q3Var2 = d3.b;
            if (ev0.a[wi1VarA.a().ordinal()] != 1) {
                p1 p1Var3 = d80.b;
                if (p1Var3 == null) {
                    my1.k("Protobuf runtime is not correctly loaded.");
                    return null;
                }
                p1Var = p1Var3;
            } else {
                p1Var = null;
            }
            br1VarB = t2.B(wi1VarA, s61Var, rs0Var, q3Var2, p1Var, pv0.a);
        }
        br1 br1Var2 = (br1) concurrentHashMap.putIfAbsent(cls, br1VarB);
        return br1Var2 != null ? br1Var2 : br1VarB;
    }
}
