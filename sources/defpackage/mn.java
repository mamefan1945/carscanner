package defpackage;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import kotlinx.serialization.descriptors.SerialDescriptor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mn {
    public final String a;
    public List b = y40.INSTANCE;
    public final ArrayList c = new ArrayList();
    public final HashSet d = new HashSet();
    public final ArrayList e = new ArrayList();
    public final ArrayList f = new ArrayList();
    public final ArrayList g = new ArrayList();

    public mn(String str) {
        this.a = str;
    }

    public static void a(mn mnVar, String str, SerialDescriptor serialDescriptor) {
        y40 y40Var = y40.INSTANCE;
        serialDescriptor.getClass();
        y40Var.getClass();
        if (!mnVar.d.add(str)) {
            StringBuilder sbV = b2.v("Element with name '", str, "' is already registered in ");
            sbV.append(mnVar.a);
            throw new IllegalArgumentException(sbV.toString().toString());
        }
        mnVar.c.add(str);
        mnVar.e.add(serialDescriptor);
        mnVar.f.add(y40Var);
        mnVar.g.add(false);
    }
}
