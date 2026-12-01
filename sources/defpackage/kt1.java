package defpackage;

import java.util.LinkedHashSet;
import java.util.Set;

/* JADX INFO: loaded from: classes.dex */
public abstract class kt1 extends gw {
    public static LinkedHashSet A(Set set, Set set2) {
        set.getClass();
        set2.getClass();
        LinkedHashSet linkedHashSet = new LinkedHashSet(wv0.B(set.size() + Integer.valueOf(set2.size()).intValue()));
        linkedHashSet.addAll(set);
        ap.A(set2, linkedHashSet);
        return linkedHashSet;
    }

    public static LinkedHashSet z(Set set, Object obj) {
        set.getClass();
        LinkedHashSet linkedHashSet = new LinkedHashSet(wv0.B(set.size() + 1));
        linkedHashSet.addAll(set);
        linkedHashSet.add(obj);
        return linkedHashSet;
    }
}
