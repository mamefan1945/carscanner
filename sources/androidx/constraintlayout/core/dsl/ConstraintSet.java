package androidx.constraintlayout.core.dsl;

import defpackage.b2;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintSet {
    public final String a;
    public final ArrayList b = new ArrayList();
    public final ArrayList c = new ArrayList();

    public ConstraintSet(String str) {
        this.a = str;
    }

    public void add(Constraint constraint) {
        this.b.add(constraint);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(b2.s(new StringBuilder(), this.a, ":{\n"));
        ArrayList arrayList = this.b;
        int i = 0;
        if (!arrayList.isEmpty()) {
            int size = arrayList.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                sb.append(((Constraint) obj).toString());
            }
        }
        ArrayList arrayList2 = this.c;
        if (!arrayList2.isEmpty()) {
            int size2 = arrayList2.size();
            while (i < size2) {
                Object obj2 = arrayList2.get(i);
                i++;
                sb.append(((Helper) obj2).toString());
            }
        }
        sb.append("},\n");
        return sb.toString();
    }

    public void add(Helper helper) {
        this.c.add(helper);
    }
}
