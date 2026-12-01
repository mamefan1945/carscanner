package androidx.navigation;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import androidx.collection.SparseArrayCompat;
import androidx.navigation.internal.NavContext;
import defpackage.dn1;
import defpackage.fr;
import defpackage.i;
import defpackage.ia3;
import defpackage.im0;
import defpackage.mi1;
import defpackage.nb;
import defpackage.pj1;
import defpackage.ts1;
import defpackage.ty1;
import defpackage.u31;
import defpackage.uo;
import defpackage.v;
import defpackage.v2;
import defpackage.x31;
import defpackage.y31;
import defpackage.z31;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.Iterator;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.internal.markers.KMappedMarker;
import kotlin.reflect.KClass;
import kotlinx.serialization.KSerializer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class NavGraph extends NavDestination implements Iterable<NavDestination>, KMappedMarker {
    public static final x31 Companion = new x31();
    public final z31 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public NavGraph(Navigator<? extends NavGraph> navigator) {
        super(navigator);
        navigator.getClass();
        this.g = new z31(this);
    }

    public static final NavDestination findStartDestination(NavGraph navGraph) {
        Companion.getClass();
        return x31.a(navGraph);
    }

    public final void addAll(NavGraph navGraph) {
        navGraph.getClass();
        z31 z31Var = this.g;
        z31Var.getClass();
        Iterator<NavDestination> it = navGraph.iterator();
        while (it.hasNext()) {
            NavDestination next = it.next();
            it.remove();
            z31Var.a(next);
        }
    }

    public final void addDestination(NavDestination navDestination) {
        navDestination.getClass();
        this.g.a(navDestination);
    }

    public final void addDestinations(Collection<? extends NavDestination> collection) {
        collection.getClass();
        z31 z31Var = this.g;
        z31Var.getClass();
        for (NavDestination navDestination : collection) {
            if (navDestination != null) {
                z31Var.a(navDestination);
            }
        }
    }

    public final void clear() {
        z31 z31Var = this.g;
        z31Var.getClass();
        y31 y31Var = new y31(z31Var);
        while (y31Var.hasNext()) {
            y31Var.next();
            y31Var.remove();
        }
    }

    @Override // androidx.navigation.NavDestination
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || !(obj instanceof NavGraph) || !super.equals(obj)) {
            return false;
        }
        NavGraph navGraph = (NavGraph) obj;
        if (getNodes().size() != navGraph.getNodes().size() || getStartDestinationId() != navGraph.getStartDestinationId()) {
            return false;
        }
        SparseArrayCompat<NavDestination> nodes = getNodes();
        nodes.getClass();
        for (NavDestination navDestination : (fr) ts1.F(new v(nodes, (byte) 5))) {
            if (!navDestination.equals(navGraph.getNodes().get(navDestination.getId()))) {
                return false;
            }
        }
        return true;
    }

    public final <T> NavDestination findNode(T t) {
        z31 z31Var = this.g;
        z31Var.getClass();
        if (t != null) {
            return z31Var.c(dn1.a(ia3.g(pj1.a(t.getClass()))), z31Var.a, false, null);
        }
        return null;
    }

    public final NavDestination findNodeComprehensive(int i, NavDestination navDestination, boolean z, NavDestination navDestination2) {
        return this.g.c(i, navDestination, z, navDestination2);
    }

    @Override // androidx.navigation.NavDestination
    public final String getDisplayName() {
        String displayName = super.getDisplayName();
        z31 z31Var = this.g;
        z31Var.getClass();
        displayName.getClass();
        return z31Var.a.getId() != 0 ? displayName : "the root navigation";
    }

    public final SparseArrayCompat<NavDestination> getNodes() {
        return this.g.b;
    }

    public final String getStartDestDisplayName() {
        z31 z31Var = this.g;
        String strValueOf = z31Var.d;
        if (strValueOf == null) {
            strValueOf = z31Var.e;
            if (strValueOf == null) {
                strValueOf = String.valueOf(z31Var.c);
            }
            z31Var.d = strValueOf;
        }
        strValueOf.getClass();
        return strValueOf;
    }

    public final int getStartDestination() {
        return this.g.c;
    }

    public final int getStartDestinationId() {
        return this.g.c;
    }

    public final String getStartDestinationRoute() {
        return this.g.e;
    }

    @Override // androidx.navigation.NavDestination
    public final int hashCode() {
        int startDestinationId = getStartDestinationId();
        SparseArrayCompat<NavDestination> nodes = getNodes();
        int size = nodes.size();
        for (int i = 0; i < size; i++) {
            startDestinationId = (((startDestinationId * 31) + nodes.keyAt(i)) * 31) + nodes.valueAt(i).hashCode();
        }
        return startDestinationId;
    }

    @Override // java.lang.Iterable
    public final Iterator<NavDestination> iterator() {
        z31 z31Var = this.g;
        z31Var.getClass();
        return new y31(z31Var);
    }

    @Override // androidx.navigation.NavDestination
    public final NavDestination.DeepLinkMatch matchDeepLink(NavDeepLinkRequest navDeepLinkRequest) {
        navDeepLinkRequest.getClass();
        NavDestination.DeepLinkMatch deepLinkMatchMatchDeepLink = super.matchDeepLink(navDeepLinkRequest);
        z31 z31Var = this.g;
        z31Var.getClass();
        return z31Var.d(deepLinkMatchMatchDeepLink, navDeepLinkRequest, true, false, z31Var.a);
    }

    public final NavDestination.DeepLinkMatch matchDeepLinkComprehensive(NavDeepLinkRequest navDeepLinkRequest, boolean z, boolean z2, NavDestination navDestination) {
        navDeepLinkRequest.getClass();
        navDestination.getClass();
        return this.g.d(super.matchDeepLink(navDeepLinkRequest), navDeepLinkRequest, z, z2, navDestination);
    }

    public final NavDestination.DeepLinkMatch matchRouteComprehensive(String str, boolean z, boolean z2, NavDestination navDestination) {
        NavDestination.DeepLinkMatch deepLinkMatch;
        str.getClass();
        navDestination.getClass();
        z31 z31Var = this.g;
        z31Var.getClass();
        NavGraph navGraph = z31Var.a;
        NavDestination.DeepLinkMatch deepLinkMatchMatchRoute = navGraph.matchRoute(str);
        NavDestination.DeepLinkMatch deepLinkMatchMatchRouteComprehensive = null;
        if (z) {
            ArrayList arrayList = new ArrayList();
            for (NavDestination navDestination2 : navGraph) {
                NavDestination.DeepLinkMatch deepLinkMatchMatchRouteComprehensive2 = im0.c(navDestination2, navDestination) ? null : navDestination2 instanceof NavGraph ? ((NavGraph) navDestination2).matchRouteComprehensive(str, true, false, navGraph) : navDestination2.matchRoute(str);
                if (deepLinkMatchMatchRouteComprehensive2 != null) {
                    arrayList.add(deepLinkMatchMatchRouteComprehensive2);
                }
            }
            deepLinkMatch = (NavDestination.DeepLinkMatch) uo.O(arrayList);
        } else {
            deepLinkMatch = null;
        }
        NavGraph parent = navGraph.getParent();
        if (parent != null && z2 && !parent.equals(navDestination)) {
            deepLinkMatchMatchRouteComprehensive = parent.matchRouteComprehensive(str, z, true, navGraph);
        }
        return (NavDestination.DeepLinkMatch) uo.O(nb.F(new NavDestination.DeepLinkMatch[]{deepLinkMatchMatchRoute, deepLinkMatch, deepLinkMatchMatchRouteComprehensive}));
    }

    @Override // androidx.navigation.NavDestination
    public final void onInflate(Context context, AttributeSet attributeSet) {
        context.getClass();
        attributeSet.getClass();
        super.onInflate(context, attributeSet);
        TypedArray typedArrayObtainAttributes = context.getResources().obtainAttributes(attributeSet, mi1.NavGraphNavigator);
        typedArrayObtainAttributes.getClass();
        int resourceId = typedArrayObtainAttributes.getResourceId(mi1.NavGraphNavigator_startDestination, 0);
        z31 z31Var = this.g;
        z31Var.f(resourceId);
        u31 u31Var = NavDestination.Companion;
        NavContext navContext = new NavContext(context);
        int i = z31Var.c;
        u31Var.getClass();
        z31Var.d = u31.a(navContext, i);
        typedArrayObtainAttributes.recycle();
    }

    public final void remove(NavDestination navDestination) {
        navDestination.getClass();
        z31 z31Var = this.g;
        z31Var.getClass();
        SparseArrayCompat sparseArrayCompat = z31Var.b;
        int iIndexOfKey = sparseArrayCompat.indexOfKey(navDestination.getId());
        if (iIndexOfKey >= 0) {
            ((NavDestination) sparseArrayCompat.valueAt(iIndexOfKey)).setParent(null);
            sparseArrayCompat.removeAt(iIndexOfKey);
        }
    }

    public final void setStartDestination(Object obj) {
        obj.getClass();
        z31 z31Var = this.g;
        z31Var.getClass();
        z31Var.e(ia3.g(pj1.a(obj.getClass())), new i(obj, (byte) 4));
    }

    @Override // androidx.navigation.NavDestination
    public final String toString() {
        StringBuilder sb = new StringBuilder(super.toString());
        NavDestination navDestinationFindNode = findNode(getStartDestinationRoute());
        if (navDestinationFindNode == null) {
            navDestinationFindNode = findNode(getStartDestinationId());
        }
        sb.append(" startDestination=");
        if (navDestinationFindNode != null) {
            sb.append("{");
            sb.append(navDestinationFindNode.toString());
            sb.append("}");
        } else if (getStartDestinationRoute() != null) {
            sb.append(getStartDestinationRoute());
        } else {
            z31 z31Var = this.g;
            String str = z31Var.d;
            if (str != null) {
                sb.append(str);
            } else {
                sb.append("0x" + Integer.toHexString(z31Var.c));
            }
        }
        return sb.toString();
    }

    public final void setStartDestination(String str) {
        str.getClass();
        z31 z31Var = this.g;
        z31Var.getClass();
        z31Var.g(str);
    }

    public final void addDestinations(NavDestination... navDestinationArr) {
        navDestinationArr.getClass();
        NavDestination[] navDestinationArr2 = (NavDestination[]) Arrays.copyOf(navDestinationArr, navDestinationArr.length);
        z31 z31Var = this.g;
        z31Var.getClass();
        for (NavDestination navDestination : navDestinationArr2) {
            z31Var.a(navDestination);
        }
    }

    public final <T> void setStartDestination() {
        im0.u();
        throw null;
    }

    public final NavDestination findNode(KClass<?> kClass) {
        kClass.getClass();
        z31 z31Var = this.g;
        z31Var.getClass();
        return z31Var.c(dn1.a(ia3.g(kClass)), z31Var.a, false, null);
    }

    public final void setStartDestination(KClass kClass) {
        kClass.getClass();
        z31 z31Var = this.g;
        z31Var.getClass();
        z31Var.e(ia3.g(kClass), new v2((byte) 25));
    }

    public final void setStartDestination(int i) {
        this.g.f(i);
    }

    public final NavDestination findNode(String str) {
        z31 z31Var = this.g;
        z31Var.getClass();
        if (str == null || ty1.x(str)) {
            return null;
        }
        return z31Var.b(str, true);
    }

    public final <T> void setStartDestination(KSerializer<T> kSerializer, Function1<? super NavDestination, String> function1) {
        kSerializer.getClass();
        function1.getClass();
        this.g.e(kSerializer, function1);
    }

    public final NavDestination findNode(String str, boolean z) {
        str.getClass();
        return this.g.b(str, z);
    }

    public final NavDestination findNode(int i) {
        z31 z31Var = this.g;
        return z31Var.c(i, z31Var.a, false, null);
    }

    public final <T> NavDestination findNode() {
        im0.u();
        throw null;
    }
}
