package defpackage;

import android.app.Activity;
import android.content.Context;
import android.net.Uri;
import android.os.Bundle;
import android.util.Log;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.ViewModelStore;
import androidx.navigation.NavArgument;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavController;
import androidx.navigation.NavDeepLinkRequest;
import androidx.navigation.NavDestination;
import androidx.navigation.NavGraph;
import androidx.navigation.NavOptions;
import androidx.navigation.Navigator;
import androidx.navigation.NavigatorProvider;
import androidx.navigation.internal.NavContext;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.HashMap;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.ListIterator;
import java.util.Map;
import java.util.Set;
import kotlin.jvm.functions.Function1;
import kotlin.reflect.KClass;
import kotlin.sequences.Sequence;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i31 {
    public static final h31 Companion = new h31();
    public static final String TAG = "NavController";
    public final iu1 A;
    public final NavController a;
    public final z21 b;
    public NavGraph c;
    public Bundle d;
    public Bundle[] e;
    public final cb f = new cb();
    public final xx1 g;
    public final cj1 h;
    public final xx1 i;
    public final cj1 j;
    public final LinkedHashMap k;
    public final LinkedHashMap l;
    public final LinkedHashMap m;
    public final LinkedHashMap n;
    public LifecycleOwner o;
    public k31 p;
    public final ArrayList q;
    public Lifecycle.State r;
    public final fd0 s;
    public NavigatorProvider t;
    public final LinkedHashMap u;
    public Function1 v;
    public e31 w;
    public final LinkedHashMap x;
    public int y;
    public final ArrayList z;

    public i31(NavController navController, z21 z21Var) {
        this.a = navController;
        this.b = z21Var;
        y40 y40Var = y40.INSTANCE;
        xx1 xx1VarA = ia3.a(y40Var);
        this.g = xx1VarA;
        this.h = new cj1(xx1VarA);
        xx1 xx1VarA2 = ia3.a(y40Var);
        this.i = xx1VarA2;
        this.j = new cj1(xx1VarA2);
        this.k = new LinkedHashMap();
        this.l = new LinkedHashMap();
        this.m = new LinkedHashMap();
        this.n = new LinkedHashMap();
        this.q = new ArrayList();
        this.r = Lifecycle.State.INITIALIZED;
        this.s = new fd0(this, (byte) 2);
        this.t = new NavigatorProvider();
        this.u = new LinkedHashMap();
        this.x = new LinkedHashMap();
        this.z = new ArrayList();
        this.A = ju1.a(1, ch.DROP_OLDEST);
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r0v11 */
    /* JADX WARN: Type inference failed for: r0v2 */
    /* JADX WARN: Type inference failed for: r0v3 */
    /* JADX WARN: Type inference failed for: r0v4, types: [androidx.navigation.NavDestination, androidx.navigation.NavGraph] */
    /* JADX WARN: Type inference failed for: r0v5, types: [androidx.navigation.NavGraph, java.lang.Object] */
    public static NavDestination i(int i, NavDestination navDestination, boolean z, NavDestination navDestination2) {
        if (navDestination.getId() == i && (navDestination2 == null || (navDestination.equals(navDestination2) && im0.c(navDestination.getParent(), navDestination2.getParent())))) {
            return navDestination;
        }
        ?? parent = navDestination instanceof NavGraph ? (NavGraph) navDestination : 0;
        if (parent == 0) {
            parent = navDestination.getParent();
            parent.getClass();
        }
        return parent.findNodeComprehensive(i, parent, z, navDestination2);
    }

    public static /* synthetic */ void z(i31 i31Var, NavBackStackEntry navBackStackEntry) {
        i31Var.y(navBackStackEntry, false, new cb());
    }

    public final ArrayList A() {
        ArrayList arrayList = new ArrayList();
        Iterator it = this.u.values().iterator();
        while (it.hasNext()) {
            Set<NavBackStackEntry> value = ((b31) it.next()).getTransitionsInProgress().getValue();
            ArrayList arrayList2 = new ArrayList();
            for (Object obj : value) {
                NavBackStackEntry navBackStackEntry = (NavBackStackEntry) obj;
                if (!arrayList.contains(navBackStackEntry) && !navBackStackEntry.getMaxLifecycle().isAtLeast(Lifecycle.State.STARTED)) {
                    arrayList2.add(obj);
                }
            }
            ap.A(arrayList2, arrayList);
        }
        ArrayList arrayList3 = new ArrayList();
        for (Object obj2 : this.f) {
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) obj2;
            if (!arrayList.contains(navBackStackEntry2) && navBackStackEntry2.getMaxLifecycle().isAtLeast(Lifecycle.State.STARTED)) {
                arrayList3.add(obj2);
            }
        }
        ap.A(arrayList3, arrayList);
        ArrayList arrayList4 = new ArrayList();
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj3 = arrayList.get(i);
            i++;
            if (!(((NavBackStackEntry) obj3).getDestination() instanceof NavGraph)) {
                arrayList4.add(obj3);
            }
        }
        return arrayList4;
    }

    public final boolean B(int i, Bundle bundle, NavOptions navOptions, Navigator.Extras extras) {
        Integer numValueOf = Integer.valueOf(i);
        LinkedHashMap linkedHashMap = this.m;
        if (!linkedHashMap.containsKey(numValueOf)) {
            return false;
        }
        String str = (String) linkedHashMap.get(Integer.valueOf(i));
        Collection collectionValues = linkedHashMap.values();
        collectionValues.getClass();
        Iterator it = collectionValues.iterator();
        while (it.hasNext()) {
            if (im0.c((String) it.next(), str)) {
                it.remove();
            }
        }
        LinkedHashMap linkedHashMap2 = this.n;
        d72.d(linkedHashMap2);
        return f(q((cb) linkedHashMap2.remove(str)), bundle, navOptions, extras);
    }

    public final void C(NavGraph navGraph, Bundle bundle) {
        Activity activity;
        navGraph.getClass();
        cb<NavBackStackEntry> cbVar = this.f;
        if (!cbVar.isEmpty() && o() == Lifecycle.State.DESTROYED) {
            my1.k("You cannot set a new graph on a NavController with entries on the back stack after the NavController has been destroyed. Please ensure that your NavHost has the same lifetime as your NavController.");
            return;
        }
        if (im0.c(this.c, navGraph)) {
            int size = navGraph.getNodes().size();
            for (int i = 0; i < size; i++) {
                NavDestination navDestinationValueAt = navGraph.getNodes().valueAt(i);
                NavGraph navGraph2 = this.c;
                navGraph2.getClass();
                int iKeyAt = navGraph2.getNodes().keyAt(i);
                NavGraph navGraph3 = this.c;
                navGraph3.getClass();
                navGraph3.getNodes().replace(iKeyAt, navDestinationValueAt);
            }
            for (NavBackStackEntry navBackStackEntry : cbVar) {
                u31 u31Var = NavDestination.Companion;
                NavDestination destination = navBackStackEntry.getDestination();
                u31Var.getClass();
                List listH = ts1.H(u31.b(destination));
                listH.getClass();
                am1 am1Var = new am1(listH);
                NavDestination navDestinationFindNode = this.c;
                navDestinationFindNode.getClass();
                Iterator it = am1Var.iterator();
                while (true) {
                    ListIterator listIterator = ((zl1) it).a;
                    if (listIterator.hasPrevious()) {
                        NavDestination navDestination = (NavDestination) listIterator.previous();
                        if (!im0.c(navDestination, this.c) || !navDestinationFindNode.equals(navGraph)) {
                            if (navDestinationFindNode instanceof NavGraph) {
                                navDestinationFindNode = ((NavGraph) navDestinationFindNode).findNode(navDestination.getId());
                                navDestinationFindNode.getClass();
                            }
                        }
                    }
                }
                navBackStackEntry.setDestination(navDestinationFindNode);
            }
            return;
        }
        NavGraph navGraph4 = this.c;
        if (navGraph4 != null) {
            ArrayList arrayList = new ArrayList(this.m.keySet());
            int size2 = arrayList.size();
            int i2 = 0;
            while (i2 < size2) {
                Object obj = arrayList.get(i2);
                i2++;
                Integer num = (Integer) obj;
                num.getClass();
                b(num.intValue());
            }
            w(navGraph4.getId(), true, false);
        }
        this.c = navGraph;
        NavController navController = this.a;
        NavContext navContext = navController.c;
        Bundle bundle2 = this.d;
        if (bundle2 != null && bundle2.containsKey("android-support-nav:controller:navigatorState:names")) {
            ArrayList<String> stringArrayList = bundle2.getStringArrayList("android-support-nav:controller:navigatorState:names");
            if (stringArrayList == null) {
                pw2.g("android-support-nav:controller:navigatorState:names");
                throw null;
            }
            int size3 = stringArrayList.size();
            int i3 = 0;
            while (i3 < size3) {
                String str = stringArrayList.get(i3);
                i3++;
                String str2 = str;
                Navigator navigator = this.t.getNavigator(str2);
                str2.getClass();
                if (bundle2.containsKey(str2)) {
                    Bundle bundle3 = bundle2.getBundle(str2);
                    if (bundle3 == null) {
                        pw2.g(str2);
                        throw null;
                    }
                    navigator.onRestoreState(bundle3);
                }
            }
        }
        Bundle[] bundleArr = this.e;
        LinkedHashMap linkedHashMap = this.u;
        if (bundleArr != null) {
            int length = bundleArr.length;
            int i4 = 0;
            while (i4 < length) {
                Bundle bundle4 = bundleArr[i4];
                bundle4.getClass();
                bundle4.setClassLoader(w21.class.getClassLoader());
                String string = bundle4.getString(y21.KEY_ID);
                if (string == null) {
                    pw2.g(y21.KEY_ID);
                    throw null;
                }
                int iD = uy1.d(bundle4, y21.KEY_DESTINATION_ID);
                Bundle bundle5 = bundle4.getBundle(y21.KEY_ARGS);
                if (bundle5 == null) {
                    pw2.g(y21.KEY_ARGS);
                    throw null;
                }
                Bundle bundle6 = bundle4.getBundle(y21.KEY_SAVED_STATE);
                if (bundle6 == null) {
                    pw2.g(y21.KEY_SAVED_STATE);
                    throw null;
                }
                int i5 = i4;
                NavDestination navDestinationG = g(iD, null);
                if (navDestinationG == null) {
                    NavDestination.Companion.getClass();
                    kq0.o(b2.v("Restoring the Navigation back stack failed: destination ", u31.a(navContext, iD), " cannot be found from the current destination "), m());
                    return;
                }
                Lifecycle.State stateO = o();
                k31 k31Var = this.p;
                navContext.getClass();
                stateO.getClass();
                Context context = navContext.getContext();
                bundle5.setClassLoader(context != null ? context.getClassLoader() : null);
                NavBackStackEntry.Companion.getClass();
                int i6 = length;
                NavBackStackEntry navBackStackEntry2 = new NavBackStackEntry(navContext, navDestinationG, bundle5, stateO, k31Var, string, bundle6, null);
                Navigator navigator2 = this.t.getNavigator(navDestinationG.getNavigatorName());
                Object b31Var = linkedHashMap.get(navigator2);
                if (b31Var == null) {
                    navigator2.getClass();
                    b31Var = new b31(navController, navigator2);
                    linkedHashMap.put(navigator2, b31Var);
                }
                cbVar.addLast(navBackStackEntry2);
                ((b31) b31Var).a(navBackStackEntry2);
                NavGraph parent = navBackStackEntry2.getDestination().getParent();
                if (parent != null) {
                    r(navBackStackEntry2, k(parent.getId()));
                }
                i4 = i5 + 1;
                length = i6;
            }
            this.b.invoke();
            this.e = null;
        }
        Collection<Navigator<? extends NavDestination>> collectionValues = this.t.getNavigators().values();
        ArrayList arrayList2 = new ArrayList();
        for (Object obj2 : collectionValues) {
            if (!((Navigator) obj2).isAttached()) {
                arrayList2.add(obj2);
            }
        }
        int size4 = arrayList2.size();
        int i7 = 0;
        while (i7 < size4) {
            Object obj3 = arrayList2.get(i7);
            i7++;
            Navigator navigator3 = (Navigator) obj3;
            Object b31Var2 = linkedHashMap.get(navigator3);
            if (b31Var2 == null) {
                navigator3.getClass();
                b31Var2 = new b31(navController, navigator3);
                linkedHashMap.put(navigator3, b31Var2);
            }
            navigator3.onAttach((b31) b31Var2);
        }
        if (this.c == null || !cbVar.isEmpty()) {
            d();
            return;
        }
        if (navController.e || (activity = navController.d) == null || !navController.handleDeepLink(activity.getIntent())) {
            NavGraph navGraph5 = this.c;
            navGraph5.getClass();
            t(navGraph5, bundle, null, null);
        }
    }

    public final void D(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) this.k.remove(navBackStackEntry);
        if (navBackStackEntry2 == null) {
            return;
        }
        LinkedHashMap linkedHashMap = this.l;
        sb sbVar = (sb) linkedHashMap.get(navBackStackEntry2);
        Integer numValueOf = sbVar != null ? Integer.valueOf(sbVar.a.decrementAndGet()) : null;
        if (numValueOf != null && numValueOf.intValue() == 0) {
            b31 b31Var = (b31) this.u.get(this.t.getNavigator(navBackStackEntry2.getDestination().getNavigatorName()));
            if (b31Var != null) {
                b31Var.markTransitionComplete(navBackStackEntry2);
            }
            linkedHashMap.remove(navBackStackEntry2);
        }
    }

    public final void E() {
        sb sbVar;
        StateFlow<Set<NavBackStackEntry>> transitionsInProgress;
        Set<NavBackStackEntry> value;
        ArrayList arrayListY = uo.Y(this.f);
        if (arrayListY.isEmpty()) {
            return;
        }
        int i = 0;
        ArrayList arrayListK = vo.k(((NavBackStackEntry) uo.M(arrayListY)).getDestination());
        ArrayList arrayList = new ArrayList();
        if (uo.M(arrayListK) instanceof wy) {
            Iterator it = uo.R(arrayListY).iterator();
            while (it.hasNext()) {
                NavDestination destination = ((NavBackStackEntry) it.next()).getDestination();
                arrayList.add(destination);
                if (!(destination instanceof wy) && !(destination instanceof NavGraph)) {
                    break;
                }
            }
        }
        HashMap map = new HashMap();
        for (NavBackStackEntry navBackStackEntry : uo.R(arrayListY)) {
            Lifecycle.State maxLifecycle = navBackStackEntry.getMaxLifecycle();
            NavDestination destination2 = navBackStackEntry.getDestination();
            NavDestination navDestination = (NavDestination) uo.H(arrayListK);
            if (navDestination != null && navDestination.getId() == destination2.getId()) {
                Lifecycle.State state = Lifecycle.State.RESUMED;
                if (maxLifecycle != state) {
                    b31 b31Var = (b31) this.u.get(this.t.getNavigator(navBackStackEntry.getDestination().getNavigatorName()));
                    if (im0.c((b31Var == null || (transitionsInProgress = b31Var.getTransitionsInProgress()) == null || (value = transitionsInProgress.getValue()) == null) ? null : Boolean.valueOf(value.contains(navBackStackEntry)), Boolean.TRUE) || ((sbVar = (sb) this.l.get(navBackStackEntry)) != null && sbVar.a.get() == 0)) {
                        map.put(navBackStackEntry, Lifecycle.State.STARTED);
                    } else {
                        map.put(navBackStackEntry, state);
                    }
                }
                NavDestination navDestination2 = (NavDestination) uo.H(arrayList);
                if (navDestination2 != null && navDestination2.getId() == destination2.getId()) {
                    ap.B(arrayList);
                }
                ap.B(arrayListK);
                NavGraph parent = destination2.getParent();
                if (parent != null) {
                    arrayListK.add(parent);
                }
            } else if (arrayList.isEmpty() || destination2.getId() != ((NavDestination) uo.G(arrayList)).getId()) {
                navBackStackEntry.setMaxLifecycle(Lifecycle.State.CREATED);
            } else {
                NavDestination navDestination3 = (NavDestination) ap.B(arrayList);
                if (maxLifecycle == Lifecycle.State.RESUMED) {
                    navBackStackEntry.setMaxLifecycle(Lifecycle.State.STARTED);
                } else {
                    Lifecycle.State state2 = Lifecycle.State.STARTED;
                    if (maxLifecycle != state2) {
                        map.put(navBackStackEntry, state2);
                    }
                }
                NavGraph parent2 = navDestination3.getParent();
                if (parent2 != null && !arrayList.contains(parent2)) {
                    arrayList.add(parent2);
                }
            }
        }
        int size = arrayListY.size();
        while (i < size) {
            Object obj = arrayListY.get(i);
            i++;
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) obj;
            Lifecycle.State state3 = (Lifecycle.State) map.get(navBackStackEntry2);
            if (state3 != null) {
                navBackStackEntry2.setMaxLifecycle(state3);
            } else {
                navBackStackEntry2.updateState();
            }
        }
    }

    public final void a(NavDestination navDestination, Bundle bundle, NavBackStackEntry navBackStackEntry, List list) {
        Bundle bundle2;
        NavGraph navGraph;
        Object objPrevious;
        Object objPrevious2;
        NavDestination destination = navBackStackEntry.getDestination();
        boolean z = destination instanceof wy;
        int i = 0;
        cb cbVar = this.f;
        if (!z) {
            while (!cbVar.isEmpty() && (((NavBackStackEntry) cbVar.last()).getDestination() instanceof wy) && w(((NavBackStackEntry) cbVar.last()).getDestination().getId(), true, false)) {
            }
        }
        cb<NavBackStackEntry> cbVar2 = new cb();
        boolean z2 = navDestination instanceof NavGraph;
        NavController navController = this.a;
        Object obj = null;
        if (z2) {
            NavDestination navDestination2 = destination;
            while (true) {
                navDestination2.getClass();
                NavGraph parent = navDestination2.getParent();
                if (parent != null) {
                    ListIterator listIterator = list.listIterator(list.size());
                    do {
                        if (!listIterator.hasPrevious()) {
                            objPrevious2 = null;
                            break;
                        }
                        objPrevious2 = listIterator.previous();
                    } while (!im0.c(((NavBackStackEntry) objPrevious2).getDestination(), parent));
                    NavBackStackEntry navBackStackEntryA = (NavBackStackEntry) objPrevious2;
                    if (navBackStackEntryA == null) {
                        bundle2 = bundle;
                        navBackStackEntryA = t21.a(NavBackStackEntry.Companion, navController.c, parent, bundle2, o(), this.p);
                    } else {
                        bundle2 = bundle;
                    }
                    cbVar2.addFirst(navBackStackEntryA);
                    if (!cbVar.isEmpty() && ((NavBackStackEntry) cbVar.last()).getDestination() == parent) {
                        z(this, (NavBackStackEntry) cbVar.last());
                    }
                } else {
                    bundle2 = bundle;
                }
                if (parent == null || parent == navDestination) {
                    break;
                } else {
                    navDestination2 = parent;
                }
            }
        } else {
            bundle2 = bundle;
        }
        NavDestination destination2 = cbVar2.isEmpty() ? destination : ((NavBackStackEntry) cbVar2.first()).getDestination();
        while (destination2 != null && g(destination2.getId(), destination2) != destination2) {
            NavGraph parent2 = destination2.getParent();
            if (parent2 != null) {
                Bundle bundle3 = (bundle2 == null || !bundle2.isEmpty()) ? bundle2 : null;
                ListIterator listIterator2 = list.listIterator(list.size());
                do {
                    if (!listIterator2.hasPrevious()) {
                        objPrevious = null;
                        break;
                    }
                    objPrevious = listIterator2.previous();
                } while (!im0.c(((NavBackStackEntry) objPrevious).getDestination(), parent2));
                NavBackStackEntry navBackStackEntryA2 = (NavBackStackEntry) objPrevious;
                if (navBackStackEntryA2 == null) {
                    navGraph = parent2;
                    navBackStackEntryA2 = t21.a(NavBackStackEntry.Companion, navController.c, navGraph, parent2.addInDefaultArgs(bundle3), o(), this.p);
                } else {
                    navGraph = parent2;
                }
                cbVar2.addFirst(navBackStackEntryA2);
            } else {
                navGraph = parent2;
            }
            destination2 = navGraph;
        }
        if (!cbVar2.isEmpty()) {
            destination = ((NavBackStackEntry) cbVar2.first()).getDestination();
        }
        while (!cbVar.isEmpty() && (((NavBackStackEntry) cbVar.last()).getDestination() instanceof NavGraph)) {
            NavDestination destination3 = ((NavBackStackEntry) cbVar.last()).getDestination();
            destination3.getClass();
            if (((NavGraph) destination3).getNodes().get(destination.getId()) != null) {
                break;
            } else {
                z(this, (NavBackStackEntry) cbVar.last());
            }
        }
        NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) cbVar.h();
        if (navBackStackEntry2 == null) {
            navBackStackEntry2 = (NavBackStackEntry) cbVar2.h();
        }
        if (!im0.c(navBackStackEntry2 != null ? navBackStackEntry2.getDestination() : null, this.c)) {
            ListIterator listIterator3 = list.listIterator(list.size());
            while (listIterator3.hasPrevious()) {
                Object objPrevious3 = listIterator3.previous();
                NavDestination destination4 = ((NavBackStackEntry) objPrevious3).getDestination();
                NavGraph navGraph2 = this.c;
                navGraph2.getClass();
                if (im0.c(destination4, navGraph2)) {
                    obj = objPrevious3;
                    break;
                }
            }
            NavBackStackEntry navBackStackEntryA3 = (NavBackStackEntry) obj;
            if (navBackStackEntryA3 == null) {
                t21 t21Var = NavBackStackEntry.Companion;
                NavContext navContext = navController.c;
                NavGraph navGraph3 = this.c;
                navGraph3.getClass();
                NavGraph navGraph4 = this.c;
                navGraph4.getClass();
                navBackStackEntryA3 = t21.a(t21Var, navContext, navGraph3, navGraph4.addInDefaultArgs(bundle2), o(), this.p);
            }
            cbVar2.addFirst(navBackStackEntryA3);
        }
        for (NavBackStackEntry navBackStackEntry3 : cbVar2) {
            Object obj2 = this.u.get(this.t.getNavigator(navBackStackEntry3.getDestination().getNavigatorName()));
            if (obj2 == null) {
                t31.f(navDestination.getNavigatorName(), "NavigatorBackStack for ", " should already be created");
                return;
            }
            ((b31) obj2).a(navBackStackEntry3);
        }
        cbVar.addAll(cbVar2);
        cbVar.addLast(navBackStackEntry);
        ArrayList arrayListQ = uo.Q(cbVar2, navBackStackEntry);
        int size = arrayListQ.size();
        while (i < size) {
            Object obj3 = arrayListQ.get(i);
            i++;
            NavBackStackEntry navBackStackEntry4 = (NavBackStackEntry) obj3;
            NavGraph parent3 = navBackStackEntry4.getDestination().getParent();
            if (parent3 != null) {
                r(navBackStackEntry4, k(parent3.getId()));
            }
        }
    }

    public final boolean b(int i) {
        LinkedHashMap linkedHashMap = this.u;
        Iterator it = linkedHashMap.values().iterator();
        while (it.hasNext()) {
            ((b31) it.next()).setNavigating(true);
        }
        d41 d41Var = new d41();
        d41Var.a = false;
        d41Var.b = true;
        d41Var.c = -1;
        d41Var.d = false;
        d41Var.e = false;
        boolean zB = B(i, null, d41Var.a(), null);
        Iterator it2 = linkedHashMap.values().iterator();
        while (it2.hasNext()) {
            ((b31) it2.next()).setNavigating(false);
        }
        return zB && w(i, true, false);
    }

    public final boolean c(String str) {
        boolean zF;
        w21 w21Var;
        LinkedHashMap linkedHashMap = this.u;
        Iterator it = linkedHashMap.values().iterator();
        while (it.hasNext()) {
            ((b31) it.next()).setNavigating(true);
        }
        NavDestination.Companion.getClass();
        int iHashCode = "android-app://androidx.navigation/".concat(str).hashCode();
        Integer numValueOf = Integer.valueOf(iHashCode);
        LinkedHashMap linkedHashMap2 = this.m;
        if (linkedHashMap2.containsKey(numValueOf)) {
            zF = B(iHashCode, null, null, null);
        } else {
            NavDestination navDestinationH = h(str);
            if (navDestinationH == null) {
                StringBuilder sbV = b2.v("Restore State failed: route ", str, " cannot be found from the current destination ");
                sbV.append(m());
                throw new IllegalStateException(sbV.toString().toString());
            }
            String str2 = (String) linkedHashMap2.get(Integer.valueOf(navDestinationH.getId()));
            Collection collectionValues = linkedHashMap2.values();
            collectionValues.getClass();
            Iterator it2 = collectionValues.iterator();
            while (it2.hasNext()) {
                if (im0.c((String) it2.next(), str2)) {
                    it2.remove();
                }
            }
            LinkedHashMap linkedHashMap3 = this.n;
            d72.d(linkedHashMap3);
            cb cbVar = (cb) linkedHashMap3.remove(str2);
            NavDestination.DeepLinkMatch deepLinkMatchMatchRoute = navDestinationH.matchRoute(str);
            deepLinkMatchMatchRoute.getClass();
            zF = !deepLinkMatchMatchRoute.hasMatchingArgs((cbVar == null || (w21Var = (w21) cbVar.h()) == null) ? null : w21Var.a.c) ? false : f(q(cbVar), null, null, null);
        }
        Iterator it3 = linkedHashMap.values().iterator();
        while (it3.hasNext()) {
            ((b31) it3.next()).setNavigating(false);
        }
        return zF && x(str, true, false);
    }

    public final boolean d() {
        cb cbVar;
        while (true) {
            cbVar = this.f;
            if (cbVar.isEmpty() || !(((NavBackStackEntry) cbVar.last()).getDestination() instanceof NavGraph)) {
                break;
            }
            z(this, (NavBackStackEntry) cbVar.last());
        }
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) cbVar.j();
        ArrayList arrayList = this.z;
        if (navBackStackEntry != null) {
            arrayList.add(navBackStackEntry);
        }
        this.y++;
        E();
        int i = this.y - 1;
        this.y = i;
        if (i == 0) {
            ArrayList arrayListY = uo.Y(arrayList);
            arrayList.clear();
            int size = arrayListY.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayListY.get(i2);
                i2++;
                NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) obj;
                ArrayList arrayList2 = this.q;
                int size2 = arrayList2.size();
                int i3 = 0;
                while (i3 < size2) {
                    Object obj2 = arrayList2.get(i3);
                    i3++;
                    ((NavController.OnDestinationChangedListener) obj2).onDestinationChanged(this.a, navBackStackEntry2.getDestination(), navBackStackEntry2.getArguments());
                }
                this.A.tryEmit(navBackStackEntry2);
            }
            ArrayList arrayList3 = new ArrayList(cbVar);
            xx1 xx1Var = this.g;
            xx1Var.getClass();
            xx1Var.f(null, arrayList3);
            ArrayList arrayListA = A();
            xx1 xx1Var2 = this.i;
            xx1Var2.getClass();
            xx1Var2.f(null, arrayListA);
        }
        return navBackStackEntry != null;
    }

    public final boolean e(ArrayList arrayList, NavDestination navDestination, boolean z, boolean z2) {
        boolean z3;
        mj1 mj1Var = new mj1();
        cb cbVar = new cb();
        int size = arrayList.size();
        final byte b = 0;
        int i = 0;
        while (true) {
            if (i >= size) {
                z3 = z2;
                break;
            }
            int i2 = i + 1;
            Navigator navigator = (Navigator) arrayList.get(i);
            mj1 mj1Var2 = new mj1();
            NavBackStackEntry navBackStackEntry = (NavBackStackEntry) this.f.last();
            z3 = z2;
            e31 e31Var = new e31(mj1Var2, mj1Var, this, z3, cbVar);
            navigator.getClass();
            navBackStackEntry.getClass();
            this.w = e31Var;
            navigator.popBackStack(navBackStackEntry, z3);
            this.w = null;
            if (!mj1Var2.element) {
                break;
            }
            i = i2;
        }
        if (z3) {
            LinkedHashMap linkedHashMap = this.m;
            if (!z) {
                Sequence sequenceG = ts1.G(navDestination, new v2((byte) 17));
                Function1 function1 = new Function1(this) { // from class: f31
                    public final /* synthetic */ i31 b;

                    {
                        this.b = this;
                    }

                    @Override // kotlin.jvm.functions.Function1
                    public final Object invoke(Object obj) {
                        boolean zContainsKey;
                        byte b2 = b;
                        i31 i31Var = this.b;
                        NavDestination navDestination2 = (NavDestination) obj;
                        switch (b2) {
                            case 0:
                                navDestination2.getClass();
                                zContainsKey = i31Var.m.containsKey(Integer.valueOf(navDestination2.getId()));
                                break;
                            default:
                                navDestination2.getClass();
                                zContainsKey = i31Var.m.containsKey(Integer.valueOf(navDestination2.getId()));
                                break;
                        }
                        return Boolean.valueOf(!zContainsKey);
                    }
                };
                sequenceG.getClass();
                j90 j90Var = new j90(new a12(sequenceG, function1, (byte) 0));
                while (j90Var.hasNext()) {
                    Integer numValueOf = Integer.valueOf(((NavDestination) j90Var.next()).getId());
                    w21 w21Var = (w21) cbVar.h();
                    linkedHashMap.put(numValueOf, w21Var != null ? w21Var.a.a : null);
                }
            }
            if (!cbVar.isEmpty()) {
                y21 y21Var = ((w21) cbVar.first()).a;
                String str = y21Var.a;
                Sequence sequenceG2 = ts1.G(g(y21Var.b, null), new v2((byte) 18));
                final byte b2 = 1;
                Function1 function2 = new Function1(this) { // from class: f31
                    public final /* synthetic */ i31 b;

                    {
                        this.b = this;
                    }

                    @Override // kotlin.jvm.functions.Function1
                    public final Object invoke(Object obj) {
                        boolean zContainsKey;
                        byte b3 = b2;
                        i31 i31Var = this.b;
                        NavDestination navDestination2 = (NavDestination) obj;
                        switch (b3) {
                            case 0:
                                navDestination2.getClass();
                                zContainsKey = i31Var.m.containsKey(Integer.valueOf(navDestination2.getId()));
                                break;
                            default:
                                navDestination2.getClass();
                                zContainsKey = i31Var.m.containsKey(Integer.valueOf(navDestination2.getId()));
                                break;
                        }
                        return Boolean.valueOf(!zContainsKey);
                    }
                };
                sequenceG2.getClass();
                j90 j90Var2 = new j90(new a12(sequenceG2, function2, (byte) 0));
                while (j90Var2.hasNext()) {
                    linkedHashMap.put(Integer.valueOf(((NavDestination) j90Var2.next()).getId()), str);
                }
                if (linkedHashMap.values().contains(str)) {
                    this.n.put(str, cbVar);
                }
            }
        }
        this.b.invoke();
        return mj1Var.element;
    }

    public final boolean f(final ArrayList arrayList, final Bundle bundle, NavOptions navOptions, Navigator.Extras extras) {
        NavBackStackEntry navBackStackEntry;
        NavDestination destination;
        ArrayList arrayList2 = new ArrayList();
        ArrayList arrayList3 = new ArrayList();
        int size = arrayList.size();
        int i = 0;
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            if (!(((NavBackStackEntry) obj).getDestination() instanceof NavGraph)) {
                arrayList3.add(obj);
            }
        }
        int size2 = arrayList3.size();
        int i3 = 0;
        while (true) {
            String navigatorName = null;
            if (i3 >= size2) {
                break;
            }
            Object obj2 = arrayList3.get(i3);
            i3++;
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) obj2;
            List list = (List) uo.N(arrayList2);
            if (list != null && (navBackStackEntry = (NavBackStackEntry) uo.M(list)) != null && (destination = navBackStackEntry.getDestination()) != null) {
                navigatorName = destination.getNavigatorName();
            }
            if (im0.c(navigatorName, navBackStackEntry2.getDestination().getNavigatorName())) {
                list.add(navBackStackEntry2);
            } else {
                arrayList2.add(vo.k(navBackStackEntry2));
            }
        }
        final mj1 mj1Var = new mj1();
        int size3 = arrayList2.size();
        while (i < size3) {
            Object obj3 = arrayList2.get(i);
            i++;
            List<NavBackStackEntry> list2 = (List) obj3;
            Navigator navigator = this.t.getNavigator(((NavBackStackEntry) uo.G(list2)).getDestination().getNavigatorName());
            final nj1 nj1Var = new nj1();
            Function1 function1 = new Function1() { // from class: g31
                @Override // kotlin.jvm.functions.Function1
                public final Object invoke(Object obj4) {
                    List listSubList;
                    NavBackStackEntry navBackStackEntry3 = (NavBackStackEntry) obj4;
                    navBackStackEntry3.getClass();
                    mj1Var.element = true;
                    ArrayList arrayList4 = arrayList;
                    int iIndexOf = arrayList4.indexOf(navBackStackEntry3);
                    if (iIndexOf != -1) {
                        nj1 nj1Var2 = nj1Var;
                        int i4 = iIndexOf + 1;
                        listSubList = arrayList4.subList(nj1Var2.element, i4);
                        nj1Var2.element = i4;
                    } else {
                        listSubList = y40.INSTANCE;
                    }
                    this.a(navBackStackEntry3.getDestination(), bundle, navBackStackEntry3, listSubList);
                    return w82.INSTANCE;
                }
            };
            navigator.getClass();
            this.v = function1;
            navigator.navigate(list2, navOptions, extras);
            this.v = null;
        }
        return mj1Var.element;
    }

    public final NavDestination g(int i, NavDestination navDestination) {
        NavDestination destination;
        NavGraph navGraph = this.c;
        if (navGraph == null) {
            return null;
        }
        if (navGraph.getId() == i) {
            NavGraph navGraph2 = this.c;
            if (navDestination == null) {
                return navGraph2;
            }
            if (im0.c(navGraph2, navDestination) && navDestination.getParent() == null) {
                return this.c;
            }
        }
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) this.f.j();
        if (navBackStackEntry == null || (destination = navBackStackEntry.getDestination()) == null) {
            destination = this.c;
            destination.getClass();
        }
        return i(i, destination, false, navDestination);
    }

    public final NavDestination h(String str) {
        NavGraph navGraph = this.c;
        if (navGraph == null) {
            return null;
        }
        if (!im0.c(navGraph.getRoute(), str)) {
            NavGraph navGraph2 = this.c;
            navGraph2.getClass();
            if (navGraph2.matchRoute(str) == null) {
                return p().findNode(str);
            }
        }
        return this.c;
    }

    public final String j(Object obj) {
        NavDestination navDestinationI = i(dn1.a(ia3.g(pj1.a(obj.getClass()))), n(), true, null);
        if (navDestinationI == null) {
            kq0.r("Destination with route ", pj1.a(obj.getClass()).getSimpleName(), " cannot be found in navigation graph ", this.c);
            return null;
        }
        Map<String, NavArgument> arguments = navDestinationI.getArguments();
        LinkedHashMap linkedHashMap = new LinkedHashMap(wv0.B(arguments.size()));
        Iterator<T> it = arguments.entrySet().iterator();
        while (it.hasNext()) {
            Map.Entry entry = (Map.Entry) it.next();
            linkedHashMap.put(entry.getKey(), ((NavArgument) entry.getValue()).getType());
        }
        return dn1.b(obj, linkedHashMap);
    }

    public final NavBackStackEntry k(int i) {
        Object objPrevious;
        cb cbVar = this.f;
        ListIterator<E> listIterator = cbVar.listIterator(cbVar.size());
        do {
            if (!listIterator.hasPrevious()) {
                objPrevious = null;
                break;
            }
            objPrevious = listIterator.previous();
        } while (((NavBackStackEntry) objPrevious).getDestination().getId() != i);
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) objPrevious;
        if (navBackStackEntry != null) {
            return navBackStackEntry;
        }
        StringBuilder sbT = b2.t(i, "No destination with ID ", " is on the NavController's back stack. The current destination is ");
        sbT.append(m());
        throw new IllegalArgumentException(sbT.toString().toString());
    }

    public final NavBackStackEntry l(String str) {
        Object objPrevious;
        NavBackStackEntry navBackStackEntry;
        cb cbVar = this.f;
        ListIterator listIterator = cbVar.listIterator(cbVar.d());
        do {
            if (!listIterator.hasPrevious()) {
                objPrevious = null;
                break;
            }
            objPrevious = listIterator.previous();
            navBackStackEntry = (NavBackStackEntry) objPrevious;
        } while (!navBackStackEntry.getDestination().hasRoute(str, navBackStackEntry.getArguments()));
        NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) objPrevious;
        if (navBackStackEntry2 != null) {
            return navBackStackEntry2;
        }
        StringBuilder sbV = b2.v("No destination with route ", str, " is on the NavController's back stack. The current destination is ");
        sbV.append(m());
        throw new IllegalArgumentException(sbV.toString().toString());
    }

    public final NavDestination m() {
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) this.f.j();
        if (navBackStackEntry != null) {
            return navBackStackEntry.getDestination();
        }
        return null;
    }

    public final NavGraph n() {
        NavGraph navGraph = this.c;
        if (navGraph != null) {
            navGraph.getClass();
            return navGraph;
        }
        my1.k("You must call setGraph() before calling getGraph()");
        return null;
    }

    public final Lifecycle.State o() {
        return this.o == null ? Lifecycle.State.CREATED : this.r;
    }

    public final NavGraph p() {
        NavDestination destination;
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) this.f.j();
        if (navBackStackEntry == null || (destination = navBackStackEntry.getDestination()) == null) {
            destination = this.c;
            destination.getClass();
        }
        NavGraph navGraph = destination instanceof NavGraph ? (NavGraph) destination : null;
        if (navGraph != null) {
            return navGraph;
        }
        NavGraph parent = destination.getParent();
        parent.getClass();
        return parent;
    }

    public final ArrayList q(cb cbVar) {
        NavDestination navDestinationN;
        Bundle bundle;
        NavContext navContext = this.a.c;
        ArrayList arrayList = new ArrayList();
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) this.f.j();
        if (navBackStackEntry == null || (navDestinationN = navBackStackEntry.getDestination()) == null) {
            navDestinationN = n();
        }
        if (cbVar != null) {
            Iterator it = cbVar.iterator();
            while (it.hasNext()) {
                w21 w21Var = (w21) it.next();
                y21 y21Var = w21Var.a;
                y21 y21Var2 = w21Var.a;
                NavDestination navDestinationI = i(y21Var.b, navDestinationN, true, null);
                if (navDestinationI == null) {
                    u31 u31Var = NavDestination.Companion;
                    int i = y21Var2.b;
                    u31Var.getClass();
                    t31.c("Restore State failed: destination ", u31.a(navContext, i), " cannot be found from the current destination ", navDestinationN);
                    return null;
                }
                Lifecycle.State stateO = o();
                ClassLoader classLoader = null;
                k31 k31Var = this.p;
                navContext.getClass();
                stateO.getClass();
                Bundle bundle2 = y21Var2.c;
                if (bundle2 != null) {
                    Context context = navContext.getContext();
                    if (context != null) {
                        classLoader = context.getClassLoader();
                    }
                    bundle2.setClassLoader(classLoader);
                    bundle = bundle2;
                } else {
                    bundle = null;
                }
                t21 t21Var = NavBackStackEntry.Companion;
                String str = y21Var2.a;
                Bundle bundle3 = y21Var2.d;
                t21Var.getClass();
                str.getClass();
                arrayList.add(new NavBackStackEntry(navContext, navDestinationI, bundle, stateO, k31Var, str, bundle3, null));
                navDestinationN = navDestinationI;
            }
        }
        return arrayList;
    }

    public final void r(NavBackStackEntry navBackStackEntry, NavBackStackEntry navBackStackEntry2) {
        this.k.put(navBackStackEntry, navBackStackEntry2);
        LinkedHashMap linkedHashMap = this.l;
        if (linkedHashMap.get(navBackStackEntry2) == null) {
            linkedHashMap.put(navBackStackEntry2, new sb());
        }
        Object obj = linkedHashMap.get(navBackStackEntry2);
        obj.getClass();
        ((sb) obj).a.incrementAndGet();
    }

    public final void s(NavDeepLinkRequest navDeepLinkRequest, NavOptions navOptions, Navigator.Extras extras) {
        if (this.c == null) {
            t31.d("Cannot navigate to ", navDeepLinkRequest, ". Navigation graph has not been set for NavController ", this.a, 46);
            return;
        }
        NavGraph navGraphP = p();
        NavDestination.DeepLinkMatch deepLinkMatchMatchDeepLinkComprehensive = navGraphP.matchDeepLinkComprehensive(navDeepLinkRequest, true, true, navGraphP);
        if (deepLinkMatchMatchDeepLinkComprehensive == null) {
            StringBuilder sb = new StringBuilder("Navigation destination that matches request ");
            sb.append(navDeepLinkRequest);
            NavGraph navGraph = this.c;
            sb.append(" cannot be found in the navigation graph ");
            sb.append(navGraph);
            throw new IllegalArgumentException(sb.toString());
        }
        Bundle bundleAddInDefaultArgs = deepLinkMatchMatchDeepLinkComprehensive.getDestination().addInDefaultArgs(deepLinkMatchMatchDeepLinkComprehensive.getMatchingArgs());
        if (bundleAddInDefaultArgs == null) {
            z40.INSTANCE.getClass();
            bundleAddInDefaultArgs = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        }
        NavDestination destination = deepLinkMatchMatchDeepLinkComprehensive.getDestination();
        NavController.b(navDeepLinkRequest, bundleAddInDefaultArgs);
        t(destination, bundleAddInDefaultArgs, navOptions, extras);
    }

    /* JADX WARN: Code duplicated, block: B:21:0x00a1  */
    /* JADX WARN: Code duplicated, block: B:29:0x00cc  */
    /* JADX WARN: Code duplicated, block: B:58:0x0180  */
    /* JADX WARN: Code duplicated, block: B:61:0x018c A[LOOP:4: B:59:0x0185->B:61:0x018c, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:65:0x01b3  */
    /* JADX WARN: Code duplicated, block: B:67:0x01c3  */
    /* JADX WARN: Code duplicated, block: B:72:0x01dc A[LOOP:6: B:70:0x01d6->B:72:0x01dc, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:74:0x01f7  */
    /* JADX WARN: Code duplicated, block: B:76:0x01fb  */
    /* JADX WARN: Code duplicated, block: B:99:0x01ce A[SYNTHETIC] */
    public final void t(final NavDestination navDestination, Bundle bundle, NavOptions navOptions, Navigator.Extras extras) {
        int i;
        boolean z;
        boolean z2;
        int iNextIndex;
        NavDestination destination;
        cb<NavBackStackEntry> cbVar;
        NavGraph parent;
        boolean zW;
        navDestination.getClass();
        LinkedHashMap linkedHashMap = this.u;
        Iterator it = linkedHashMap.values().iterator();
        while (true) {
            if (!it.hasNext()) {
                break;
            } else {
                ((b31) it.next()).setNavigating(true);
            }
        }
        final mj1 mj1Var = new mj1();
        if (navOptions == null) {
            z = false;
        } else {
            if (navOptions.getPopUpToRoute() != null) {
                String popUpToRoute = navOptions.getPopUpToRoute();
                popUpToRoute.getClass();
                zW = x(popUpToRoute, navOptions.isPopUpToInclusive(), navOptions.shouldPopUpToSaveState());
            } else if (navOptions.getPopUpToRouteClass() != null) {
                KClass<?> popUpToRouteClass = navOptions.getPopUpToRouteClass();
                popUpToRouteClass.getClass();
                zW = w(dn1.a(ia3.g(popUpToRouteClass)), navOptions.isPopUpToInclusive(), navOptions.shouldPopUpToSaveState());
            } else if (navOptions.getPopUpToRouteObject() != null) {
                Object popUpToRouteObject = navOptions.getPopUpToRouteObject();
                popUpToRouteObject.getClass();
                zW = x(j(popUpToRouteObject), navOptions.isPopUpToInclusive(), navOptions.shouldPopUpToSaveState());
            } else if (navOptions.getPopUpToId() != -1) {
                zW = w(navOptions.getPopUpToId(), navOptions.isPopUpToInclusive(), navOptions.shouldPopUpToSaveState());
            } else {
                z = false;
            }
            z = zW;
        }
        final Bundle bundleAddInDefaultArgs = navDestination.addInDefaultArgs(bundle);
        if (navOptions == null || !navOptions.shouldRestoreState()) {
            if (navOptions == null && navOptions.shouldLaunchSingleTop()) {
                cb cbVar2 = this.f;
                NavBackStackEntry navBackStackEntry = (NavBackStackEntry) cbVar2.j();
                ListIterator listIterator = cbVar2.listIterator(cbVar2.d());
                while (true) {
                    if (listIterator.hasPrevious()) {
                        if (((NavBackStackEntry) listIterator.previous()).getDestination() == navDestination) {
                            iNextIndex = listIterator.nextIndex();
                            break;
                        }
                    } else {
                        iNextIndex = -1;
                        break;
                    }
                }
                if (iNextIndex == -1) {
                    z2 = false;
                } else if (navDestination instanceof NavGraph) {
                    NavGraph.Companion.getClass();
                    Sequence sequenceG = ts1.G((NavGraph) navDestination, new v2((byte) 24));
                    v2 v2Var = new v2((byte) 19);
                    sequenceG.getClass();
                    List listH = ts1.H(new a12(sequenceG, v2Var, (byte) 1));
                    if (cbVar2.c - iNextIndex == listH.size()) {
                        List listSubList = cbVar2.subList(iNextIndex, cbVar2.c);
                        ArrayList arrayList = new ArrayList(wo.z(listSubList, 10));
                        Iterator it2 = listSubList.iterator();
                        while (it2.hasNext()) {
                            arrayList.add(Integer.valueOf(((NavBackStackEntry) it2.next()).getDestination().getId()));
                        }
                        if (arrayList.equals(listH)) {
                            cbVar = new cb();
                            for (i = 1; cbVar2.size() - i >= iNextIndex; i = 1) {
                                NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) ap.C(cbVar2);
                                D(navBackStackEntry2);
                                cbVar.addFirst(new NavBackStackEntry(navBackStackEntry2, navBackStackEntry2.getDestination().addInDefaultArgs(bundle)));
                            }
                            for (NavBackStackEntry navBackStackEntry3 : cbVar) {
                                parent = navBackStackEntry3.getDestination().getParent();
                                if (parent != null) {
                                    r(navBackStackEntry3, k(parent.getId()));
                                }
                                cbVar2.addLast(navBackStackEntry3);
                            }
                            for (NavBackStackEntry navBackStackEntry4 : cbVar) {
                                this.t.getNavigator(navBackStackEntry4.getDestination().getNavigatorName()).onLaunchSingleTop(navBackStackEntry4);
                            }
                            z2 = true;
                        }
                    }
                    z2 = false;
                } else if (navBackStackEntry == null || (destination = navBackStackEntry.getDestination()) == null || navDestination.getId() != destination.getId()) {
                    z2 = false;
                } else {
                    cbVar = new cb();
                    while (cbVar2.size() - i >= iNextIndex) {
                        NavBackStackEntry navBackStackEntry5 = (NavBackStackEntry) ap.C(cbVar2);
                        D(navBackStackEntry5);
                        cbVar.addFirst(new NavBackStackEntry(navBackStackEntry5, navBackStackEntry5.getDestination().addInDefaultArgs(bundle)));
                    }
                    while (r4.hasNext()) {
                        parent = navBackStackEntry3.getDestination().getParent();
                        if (parent != null) {
                            r(navBackStackEntry3, k(parent.getId()));
                        }
                        cbVar2.addLast(navBackStackEntry3);
                    }
                    while (r1.hasNext()) {
                        this.t.getNavigator(navBackStackEntry4.getDestination().getNavigatorName()).onLaunchSingleTop(navBackStackEntry4);
                    }
                    z2 = true;
                }
            } else {
                z2 = false;
            }
            if (!z2) {
                NavBackStackEntry navBackStackEntryA = t21.a(NavBackStackEntry.Companion, this.a.c, navDestination, bundleAddInDefaultArgs, o(), this.p);
                Navigator navigator = this.t.getNavigator(navDestination.getNavigatorName());
                List<NavBackStackEntry> listH2 = vo.h(navBackStackEntryA);
                Function1 function1 = new Function1() { // from class: d31
                    @Override // kotlin.jvm.functions.Function1
                    public final Object invoke(Object obj) {
                        NavBackStackEntry navBackStackEntry6 = (NavBackStackEntry) obj;
                        navBackStackEntry6.getClass();
                        mj1Var.element = true;
                        this.a(navDestination, bundleAddInDefaultArgs, navBackStackEntry6, y40.INSTANCE);
                        return w82.INSTANCE;
                    }
                };
                navigator.getClass();
                this.v = function1;
                navigator.navigate(listH2, navOptions, extras);
                this.v = null;
            }
        } else if (this.m.containsKey(Integer.valueOf(navDestination.getId()))) {
            mj1Var.element = B(navDestination.getId(), bundleAddInDefaultArgs, navOptions, extras);
            z2 = false;
        } else {
            if (navOptions == null) {
                z2 = false;
            } else {
                z2 = false;
            }
            if (!z2) {
                NavBackStackEntry navBackStackEntryA2 = t21.a(NavBackStackEntry.Companion, this.a.c, navDestination, bundleAddInDefaultArgs, o(), this.p);
                Navigator navigator2 = this.t.getNavigator(navDestination.getNavigatorName());
                List<NavBackStackEntry> listH3 = vo.h(navBackStackEntryA2);
                Function1 function2 = new Function1() { // from class: d31
                    @Override // kotlin.jvm.functions.Function1
                    public final Object invoke(Object obj) {
                        NavBackStackEntry navBackStackEntry6 = (NavBackStackEntry) obj;
                        navBackStackEntry6.getClass();
                        mj1Var.element = true;
                        this.a(navDestination, bundleAddInDefaultArgs, navBackStackEntry6, y40.INSTANCE);
                        return w82.INSTANCE;
                    }
                };
                navigator2.getClass();
                this.v = function2;
                navigator2.navigate(listH3, navOptions, extras);
                this.v = null;
            }
        }
        this.b.invoke();
        Iterator it3 = linkedHashMap.values().iterator();
        while (it3.hasNext()) {
            ((b31) it3.next()).setNavigating(false);
        }
        if (z || mj1Var.element || z2) {
            d();
        } else {
            E();
        }
    }

    public final void u(String str, NavOptions navOptions, Navigator.Extras extras) {
        if (this.c == null) {
            t31.d("Cannot navigate to ", str, ". Navigation graph has not been set for NavController ", this, 46);
            return;
        }
        NavGraph navGraphP = p();
        NavDestination.DeepLinkMatch deepLinkMatchMatchRouteComprehensive = navGraphP.matchRouteComprehensive(str, true, true, navGraphP);
        if (deepLinkMatchMatchRouteComprehensive == null) {
            StringBuilder sbV = b2.v("Navigation destination that matches route ", str, " cannot be found in the navigation graph ");
            sbV.append(this.c);
            throw new IllegalArgumentException(sbV.toString());
        }
        NavDestination destination = deepLinkMatchMatchRouteComprehensive.getDestination();
        Bundle bundleAddInDefaultArgs = destination.addInDefaultArgs(deepLinkMatchMatchRouteComprehensive.getMatchingArgs());
        if (bundleAddInDefaultArgs == null) {
            z40.INSTANCE.getClass();
            bundleAddInDefaultArgs = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        }
        NavDestination destination2 = deepLinkMatchMatchRouteComprehensive.getDestination();
        r31 r31Var = s31.Companion;
        u31 u31Var = NavDestination.Companion;
        String route = destination.getRoute();
        u31Var.getClass();
        String strConcat = route != null ? "android-app://androidx.navigation/".concat(route) : "";
        l41.INSTANCE.getClass();
        Uri uri = Uri.parse(strConcat);
        uri.getClass();
        r31Var.getClass();
        NavController.b(new NavDeepLinkRequest(uri, null, null), bundleAddInDefaultArgs);
        t(destination2, bundleAddInDefaultArgs, navOptions, extras);
    }

    public final boolean v(int i, boolean z, boolean z2) {
        return w(i, z, z2) && d();
    }

    public final boolean w(int i, boolean z, boolean z2) {
        NavDestination destination;
        cb cbVar = this.f;
        if (cbVar.isEmpty()) {
            return false;
        }
        ArrayList arrayList = new ArrayList();
        Iterator it = uo.R(cbVar).iterator();
        do {
            if (!it.hasNext()) {
                destination = null;
                break;
            }
            destination = ((NavBackStackEntry) it.next()).getDestination();
            Navigator navigator = this.t.getNavigator(destination.getNavigatorName());
            if (z || destination.getId() != i) {
                arrayList.add(navigator);
            }
        } while (destination.getId() != i);
        if (destination != null) {
            return e(arrayList, destination, z, z2);
        }
        u31 u31Var = NavDestination.Companion;
        NavContext navContext = this.a.c;
        u31Var.getClass();
        String strA = u31.a(navContext, i);
        du0.Companion.getClass();
        Log.i(TAG, "Ignoring popBackStack to destination " + strA + " as it was not found on the current back stack");
        return false;
    }

    public final boolean x(String str, boolean z, boolean z2) {
        Object objPrevious;
        boolean zHasRoute;
        cb cbVar = this.f;
        if (cbVar.isEmpty()) {
            return false;
        }
        ArrayList arrayList = new ArrayList();
        ListIterator listIterator = cbVar.listIterator(cbVar.d());
        do {
            if (!listIterator.hasPrevious()) {
                objPrevious = null;
                break;
            }
            objPrevious = listIterator.previous();
            NavBackStackEntry navBackStackEntry = (NavBackStackEntry) objPrevious;
            zHasRoute = navBackStackEntry.getDestination().hasRoute(str, navBackStackEntry.getArguments());
            if (z || !zHasRoute) {
                arrayList.add(this.t.getNavigator(navBackStackEntry.getDestination().getNavigatorName()));
            }
        } while (!zHasRoute);
        NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) objPrevious;
        NavDestination destination = navBackStackEntry2 != null ? navBackStackEntry2.getDestination() : null;
        if (destination != null) {
            return e(arrayList, destination, z, z2);
        }
        du0.Companion.getClass();
        Log.i(TAG, "Ignoring popBackStack to route " + str + " as it was not found on the current back stack");
        return false;
    }

    public final void y(NavBackStackEntry navBackStackEntry, boolean z, cb cbVar) {
        k31 k31Var;
        StateFlow<Set<NavBackStackEntry>> transitionsInProgress;
        Set<NavBackStackEntry> value;
        navBackStackEntry.getClass();
        cb cbVar2 = this.f;
        NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) cbVar2.last();
        if (!im0.c(navBackStackEntry2, navBackStackEntry)) {
            StringBuilder sb = new StringBuilder("Attempted to pop ");
            sb.append(navBackStackEntry.getDestination());
            NavDestination destination = navBackStackEntry2.getDestination();
            sb.append(", which is not the top of the back stack (");
            sb.append(destination);
            sb.append(')');
            throw new IllegalStateException(sb.toString().toString());
        }
        ap.C(cbVar2);
        b31 b31Var = (b31) this.u.get(this.t.getNavigator(navBackStackEntry2.getDestination().getNavigatorName()));
        boolean z2 = true;
        if ((b31Var == null || (transitionsInProgress = b31Var.getTransitionsInProgress()) == null || (value = transitionsInProgress.getValue()) == null || !value.contains(navBackStackEntry2)) && !this.l.containsKey(navBackStackEntry2)) {
            z2 = false;
        }
        Lifecycle.State currentState = navBackStackEntry2.getLifecycle().getCurrentState();
        Lifecycle.State state = Lifecycle.State.CREATED;
        if (currentState.isAtLeast(state)) {
            if (z) {
                navBackStackEntry2.setMaxLifecycle(state);
                cbVar.addFirst(new w21(navBackStackEntry2));
            }
            if (z2) {
                navBackStackEntry2.setMaxLifecycle(state);
            } else {
                navBackStackEntry2.setMaxLifecycle(Lifecycle.State.DESTROYED);
                D(navBackStackEntry2);
            }
        }
        if (z || z2 || (k31Var = this.p) == null) {
            return;
        }
        String id = navBackStackEntry2.getId();
        id.getClass();
        ViewModelStore viewModelStore = (ViewModelStore) k31Var.b.remove(id);
        if (viewModelStore != null) {
            viewModelStore.clear();
        }
    }
}
