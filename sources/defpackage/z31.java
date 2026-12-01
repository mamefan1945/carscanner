package defpackage;

import androidx.collection.SparseArrayCompat;
import androidx.navigation.NavDeepLinkRequest;
import androidx.navigation.NavDestination;
import androidx.navigation.NavGraph;
import java.util.ArrayList;
import java.util.Iterator;
import kotlin.jvm.functions.Function1;
import kotlinx.serialization.KSerializer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z31 {
    public final NavGraph a;
    public final SparseArrayCompat b = new SparseArrayCompat(0, 1, null);
    public int c;
    public String d;
    public String e;

    public z31(NavGraph navGraph) {
        this.a = navGraph;
    }

    public final void a(NavDestination navDestination) {
        navDestination.getClass();
        int id = navDestination.getId();
        String route = navDestination.getRoute();
        if (id == 0 && route == null) {
            jj1.h("Destinations must have an id or route. Call setId(), setRoute(), or include an android:id or app:route in your navigation XML.");
            return;
        }
        NavGraph navGraph = this.a;
        if (navGraph.getRoute() != null && im0.c(route, navGraph.getRoute())) {
            kq0.r("Destination ", navDestination, " cannot have the same route as graph ", navGraph);
            return;
        }
        if (id == navGraph.getId()) {
            kq0.r("Destination ", navDestination, " cannot have the same id as graph ", navGraph);
            return;
        }
        SparseArrayCompat sparseArrayCompat = this.b;
        NavDestination navDestination2 = (NavDestination) sparseArrayCompat.get(id);
        if (navDestination2 == navDestination) {
            return;
        }
        if (navDestination.getParent() != null) {
            my1.k("Destination already has a parent set. Call NavGraph.remove() to remove the previous parent.");
            return;
        }
        if (navDestination2 != null) {
            navDestination2.setParent(null);
        }
        navDestination.setParent(navGraph);
        sparseArrayCompat.put(navDestination.getId(), navDestination);
    }

    public final NavDestination b(String str, boolean z) {
        Object next;
        NavDestination navDestination;
        Iterator it = ((fr) ts1.F(new v(this.b, (byte) 5))).iterator();
        do {
            if (!it.hasNext()) {
                next = null;
                break;
            }
            next = it.next();
            navDestination = (NavDestination) next;
            if (bz1.r(navDestination.getRoute(), str, false)) {
                break;
            }
        } while (navDestination.matchRoute(str) == null);
        NavDestination navDestination2 = (NavDestination) next;
        if (navDestination2 != null) {
            return navDestination2;
        }
        if (z) {
            NavGraph navGraph = this.a;
            if (navGraph.getParent() != null) {
                NavGraph parent = navGraph.getParent();
                parent.getClass();
                return parent.findNode(str);
            }
        }
        return null;
    }

    public final NavDestination c(int i, NavDestination navDestination, boolean z, NavDestination navDestination2) {
        SparseArrayCompat sparseArrayCompat = this.b;
        NavDestination navDestinationFindNodeComprehensive = (NavDestination) sparseArrayCompat.get(i);
        if (navDestination2 != null) {
            if (im0.c(navDestinationFindNodeComprehensive, navDestination2) && im0.c(navDestinationFindNodeComprehensive.getParent(), navDestination2.getParent())) {
                return navDestinationFindNodeComprehensive;
            }
            navDestinationFindNodeComprehensive = null;
        } else if (navDestinationFindNodeComprehensive != null) {
            return navDestinationFindNodeComprehensive;
        }
        NavDestination navDestination3 = this.a;
        if (z) {
            Iterator it = ((fr) ts1.F(new v(sparseArrayCompat, (byte) 5))).iterator();
            do {
                if (!it.hasNext()) {
                    navDestinationFindNodeComprehensive = null;
                    break;
                }
                NavDestination navDestination4 = (NavDestination) it.next();
                navDestinationFindNodeComprehensive = (!(navDestination4 instanceof NavGraph) || navDestination4.equals(navDestination)) ? null : ((NavGraph) navDestination4).findNodeComprehensive(i, navDestination3, true, navDestination2);
            } while (navDestinationFindNodeComprehensive == null);
        }
        if (navDestinationFindNodeComprehensive != null) {
            return navDestinationFindNodeComprehensive;
        }
        if (navDestination3.getParent() == null || im0.c(navDestination3.getParent(), navDestination)) {
            return null;
        }
        NavGraph parent = navDestination3.getParent();
        parent.getClass();
        return parent.findNodeComprehensive(i, navDestination3, z, navDestination2);
    }

    public final NavDestination.DeepLinkMatch d(NavDestination.DeepLinkMatch deepLinkMatch, NavDeepLinkRequest navDeepLinkRequest, boolean z, boolean z2, NavDestination navDestination) {
        NavDestination.DeepLinkMatch deepLinkMatch2;
        NavGraph navGraph = this.a;
        NavDestination.DeepLinkMatch deepLinkMatchMatchDeepLinkComprehensive = null;
        if (z) {
            ArrayList arrayList = new ArrayList();
            for (NavDestination navDestination2 : navGraph) {
                NavDestination.DeepLinkMatch deepLinkMatchMatchDeepLink = !im0.c(navDestination2, navDestination) ? navDestination2.matchDeepLink(navDeepLinkRequest) : null;
                if (deepLinkMatchMatchDeepLink != null) {
                    arrayList.add(deepLinkMatchMatchDeepLink);
                }
            }
            deepLinkMatch2 = (NavDestination.DeepLinkMatch) uo.O(arrayList);
        } else {
            deepLinkMatch2 = null;
        }
        NavGraph parent = navGraph.getParent();
        if (parent != null && z2 && !parent.equals(navDestination)) {
            deepLinkMatchMatchDeepLinkComprehensive = parent.matchDeepLinkComprehensive(navDeepLinkRequest, z, true, navGraph);
        }
        return (NavDestination.DeepLinkMatch) uo.O(nb.F(new NavDestination.DeepLinkMatch[]{deepLinkMatch, deepLinkMatch2, deepLinkMatchMatchDeepLinkComprehensive}));
    }

    public final void e(KSerializer kSerializer, Function1 function1) {
        int iA = dn1.a(kSerializer);
        NavDestination navDestinationC = c(iA, this.a, false, null);
        if (navDestinationC == null) {
            t31.f(kSerializer.getDescriptor().getSerialName(), "Cannot find startDestination ", " from NavGraph. Ensure the starting NavDestination was added with route from KClass.");
        } else {
            g((String) function1.invoke(navDestinationC));
            this.c = iA;
        }
    }

    public final void f(int i) {
        NavGraph navGraph = this.a;
        if (i != navGraph.getId()) {
            if (this.e != null) {
                g(null);
            }
            this.c = i;
            this.d = null;
            return;
        }
        throw new IllegalArgumentException(("Start destination " + i + " cannot use the same id as the graph " + navGraph).toString());
    }

    public final void g(String str) {
        int iHashCode;
        if (str == null) {
            iHashCode = 0;
        } else {
            NavGraph navGraph = this.a;
            if (str.equals(navGraph.getRoute())) {
                kq0.r("Start destination ", str, " cannot use the same route as the graph ", navGraph);
                return;
            } else if (ty1.x(str)) {
                jj1.h("Cannot have an empty start destination route");
                return;
            } else {
                NavDestination.Companion.getClass();
                iHashCode = "android-app://androidx.navigation/".concat(str).hashCode();
            }
        }
        this.c = iHashCode;
        this.e = str;
    }
}
