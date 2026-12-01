package defpackage;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dw2 implements r21 {
    public final Set a;
    public final boolean b;
    public final int c;
    public final ht2 d;
    public final boolean f;
    public final ArrayList e = new ArrayList();
    public final HashMap g = new HashMap();

    public dw2(HashSet hashSet, boolean z, int i, ht2 ht2Var, ArrayList arrayList, boolean z2) {
        this.a = hashSet;
        this.b = z;
        this.c = i;
        this.d = ht2Var;
        this.f = z2;
        if (arrayList != null) {
            int size = arrayList.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                String str = (String) obj;
                if (str.startsWith("custom:")) {
                    String[] strArrSplit = str.split(":", 3);
                    if (strArrSplit.length == 3) {
                        if ("true".equals(strArrSplit[2])) {
                            this.g.put(strArrSplit[1], Boolean.TRUE);
                        } else if ("false".equals(strArrSplit[2])) {
                            this.g.put(strArrSplit[1], Boolean.FALSE);
                        }
                    }
                } else {
                    this.e.add(str);
                }
            }
        }
    }

    @Override // defpackage.bz0
    public final int a() {
        return this.c;
    }

    @Override // defpackage.bz0
    public final boolean b() {
        return this.f;
    }

    @Override // defpackage.bz0
    public final boolean c() {
        return this.b;
    }

    @Override // defpackage.bz0
    public final Set d() {
        return this.a;
    }
}
