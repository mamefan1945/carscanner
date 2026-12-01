package defpackage;

import java.util.Iterator;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ty2 extends zv2 implements Set {
    public transient hx2 b;

    @Override // java.util.Collection, java.util.Set
    public final boolean equals(Object obj) {
        if (obj == this || obj == this) {
            return true;
        }
        if (obj instanceof Set) {
            Set set = (Set) obj;
            try {
                return size() == set.size() && containsAll(set);
            } catch (ClassCastException | NullPointerException unused) {
            }
        }
        return false;
    }

    @Override // defpackage.zv2
    public hx2 g() {
        hx2 hx2Var = this.b;
        if (hx2Var != null) {
            return hx2Var;
        }
        hx2 hx2VarJ = j();
        this.b = hx2VarJ;
        return hx2VarJ;
    }

    @Override // java.util.Collection, java.util.Set
    public final int hashCode() {
        Iterator it = iterator();
        int iHashCode = 0;
        while (it.hasNext()) {
            Object next = it.next();
            iHashCode += next != null ? next.hashCode() : 0;
        }
        return iHashCode;
    }

    public hx2 j() {
        Object[] array = toArray(zv2.a);
        nw2 nw2Var = hx2.b;
        return hx2.k(array.length, array);
    }
}
