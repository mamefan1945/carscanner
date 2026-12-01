package androidx.navigation;

import android.os.Bundle;
import defpackage.b50;
import defpackage.cj1;
import defpackage.ia3;
import defpackage.im0;
import defpackage.kt1;
import defpackage.rc;
import defpackage.uo;
import defpackage.wv0;
import defpackage.xx1;
import defpackage.y40;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.ListIterator;
import java.util.NoSuchElementException;
import java.util.Set;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class NavigatorState {
    public final rc a = new rc(14);
    public final xx1 b;
    public final xx1 c;
    public boolean d;
    public final cj1 e;
    public final cj1 f;

    public NavigatorState() {
        xx1 xx1VarA = ia3.a(y40.INSTANCE);
        this.b = xx1VarA;
        xx1 xx1VarA2 = ia3.a(b50.INSTANCE);
        this.c = xx1VarA2;
        this.e = new cj1(xx1VarA);
        this.f = new cj1(xx1VarA2);
    }

    public abstract NavBackStackEntry createBackStackEntry(NavDestination navDestination, Bundle bundle);

    public final StateFlow<List<NavBackStackEntry>> getBackStack() {
        return this.e;
    }

    public final StateFlow<Set<NavBackStackEntry>> getTransitionsInProgress() {
        return this.f;
    }

    public final boolean isNavigating() {
        return this.d;
    }

    public void markTransitionComplete(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        xx1 xx1Var = this.c;
        Set set = (Set) xx1Var.getValue();
        set.getClass();
        LinkedHashSet linkedHashSet = new LinkedHashSet(wv0.B(set.size()));
        boolean z = false;
        for (Object obj : set) {
            boolean z2 = true;
            if (!z && im0.c(obj, navBackStackEntry)) {
                z = true;
                z2 = false;
            }
            if (z2) {
                linkedHashSet.add(obj);
            }
        }
        xx1Var.getClass();
        xx1Var.f(null, linkedHashSet);
    }

    public void onLaunchSingleTop(NavBackStackEntry navBackStackEntry) {
        int iNextIndex;
        navBackStackEntry.getClass();
        synchronized (this.a) {
            try {
                ArrayList arrayListY = uo.Y(getBackStack().getValue());
                ListIterator listIterator = arrayListY.listIterator(arrayListY.size());
                while (true) {
                    if (!listIterator.hasPrevious()) {
                        iNextIndex = -1;
                        break;
                    } else if (im0.c(((NavBackStackEntry) listIterator.previous()).getId(), navBackStackEntry.getId())) {
                        iNextIndex = listIterator.nextIndex();
                        break;
                    }
                }
                arrayListY.set(iNextIndex, navBackStackEntry);
                xx1 xx1Var = this.b;
                xx1Var.getClass();
                xx1Var.f(null, arrayListY);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public void onLaunchSingleTopWithTransition(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        List list = (List) this.e.a.getValue();
        ListIterator listIterator = list.listIterator(list.size());
        while (listIterator.hasPrevious()) {
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) listIterator.previous();
            if (im0.c(navBackStackEntry2.getId(), navBackStackEntry.getId())) {
                xx1 xx1Var = this.c;
                LinkedHashSet linkedHashSetZ = kt1.z(kt1.z((Set) xx1Var.getValue(), navBackStackEntry2), navBackStackEntry);
                xx1Var.getClass();
                xx1Var.f(null, linkedHashSetZ);
                onLaunchSingleTop(navBackStackEntry);
                return;
            }
        }
        throw new NoSuchElementException("List contains no element matching the predicate.");
    }

    public void pop(NavBackStackEntry navBackStackEntry, boolean z) {
        navBackStackEntry.getClass();
        synchronized (this.a) {
            try {
                xx1 xx1Var = this.b;
                Iterable iterable = (Iterable) xx1Var.getValue();
                ArrayList arrayList = new ArrayList();
                for (Object obj : iterable) {
                    if (im0.c((NavBackStackEntry) obj, navBackStackEntry)) {
                        break;
                    } else {
                        arrayList.add(obj);
                    }
                }
                xx1Var.getClass();
                xx1Var.f(null, arrayList);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public void popWithTransition(NavBackStackEntry navBackStackEntry, boolean z) {
        Object objPrevious;
        navBackStackEntry.getClass();
        xx1 xx1Var = this.c;
        Iterable iterable = (Iterable) xx1Var.getValue();
        boolean z2 = iterable instanceof Collection;
        cj1 cj1Var = this.e;
        if (!z2 || !((Collection) iterable).isEmpty()) {
            Iterator it = iterable.iterator();
            while (it.hasNext()) {
                if (((NavBackStackEntry) it.next()) == navBackStackEntry) {
                    Iterable iterable2 = (Iterable) cj1Var.a.getValue();
                    if ((iterable2 instanceof Collection) && ((Collection) iterable2).isEmpty()) {
                        return;
                    }
                    Iterator it2 = iterable2.iterator();
                    while (it2.hasNext()) {
                        if (((NavBackStackEntry) it2.next()) == navBackStackEntry) {
                            break;
                        }
                    }
                    return;
                }
            }
        }
        LinkedHashSet linkedHashSetZ = kt1.z((Set) xx1Var.getValue(), navBackStackEntry);
        xx1Var.getClass();
        xx1Var.f(null, linkedHashSetZ);
        List list = (List) cj1Var.a.getValue();
        ListIterator listIterator = list.listIterator(list.size());
        while (true) {
            if (!listIterator.hasPrevious()) {
                objPrevious = null;
                break;
            }
            objPrevious = listIterator.previous();
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) objPrevious;
            if (!im0.c(navBackStackEntry2, navBackStackEntry) && ((List) cj1Var.a.getValue()).lastIndexOf(navBackStackEntry2) < ((List) cj1Var.a.getValue()).lastIndexOf(navBackStackEntry)) {
                break;
            }
        }
        NavBackStackEntry navBackStackEntry3 = (NavBackStackEntry) objPrevious;
        if (navBackStackEntry3 != null) {
            LinkedHashSet linkedHashSetZ2 = kt1.z((Set) xx1Var.getValue(), navBackStackEntry3);
            xx1Var.getClass();
            xx1Var.f(null, linkedHashSetZ2);
        }
        pop(navBackStackEntry, z);
    }

    public void prepareForTransition(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        xx1 xx1Var = this.c;
        LinkedHashSet linkedHashSetZ = kt1.z((Set) xx1Var.getValue(), navBackStackEntry);
        xx1Var.getClass();
        xx1Var.f(null, linkedHashSetZ);
    }

    public void push(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        synchronized (this.a) {
            xx1 xx1Var = this.b;
            ArrayList arrayListQ = uo.Q((Collection) xx1Var.getValue(), navBackStackEntry);
            xx1Var.getClass();
            xx1Var.f(null, arrayListQ);
        }
    }

    public void pushWithTransition(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        xx1 xx1Var = this.c;
        Iterable iterable = (Iterable) xx1Var.getValue();
        boolean z = iterable instanceof Collection;
        cj1 cj1Var = this.e;
        if (!z || !((Collection) iterable).isEmpty()) {
            Iterator it = iterable.iterator();
            while (it.hasNext()) {
                if (((NavBackStackEntry) it.next()) == navBackStackEntry) {
                    Iterable iterable2 = (Iterable) cj1Var.a.getValue();
                    if (!(iterable2 instanceof Collection) || !((Collection) iterable2).isEmpty()) {
                        Iterator it2 = iterable2.iterator();
                        while (it2.hasNext()) {
                            if (((NavBackStackEntry) it2.next()) == navBackStackEntry) {
                                return;
                            }
                        }
                        break;
                    }
                    break;
                }
            }
        }
        NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) uo.N((List) cj1Var.a.getValue());
        if (navBackStackEntry2 != null) {
            LinkedHashSet linkedHashSetZ = kt1.z((Set) xx1Var.getValue(), navBackStackEntry2);
            xx1Var.getClass();
            xx1Var.f(null, linkedHashSetZ);
        }
        LinkedHashSet linkedHashSetZ2 = kt1.z((Set) xx1Var.getValue(), navBackStackEntry);
        xx1Var.getClass();
        xx1Var.f(null, linkedHashSetZ2);
        push(navBackStackEntry);
    }

    public final void setNavigating(boolean z) {
        this.d = z;
    }
}
