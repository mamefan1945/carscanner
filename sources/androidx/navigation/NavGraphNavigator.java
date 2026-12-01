package androidx.navigation;

import android.os.Bundle;
import defpackage.a41;
import defpackage.ah2;
import defpackage.b2;
import defpackage.h6;
import defpackage.jj1;
import defpackage.oj1;
import defpackage.t31;
import defpackage.vo;
import defpackage.y51;
import defpackage.z40;
import defpackage.z91;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.List;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@y51("navigation")
public class NavGraphNavigator extends Navigator<NavGraph> {
    public static final a41 Companion = new a41();
    public static final String NAME = "navigation";
    public final NavigatorProvider c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public NavGraphNavigator(NavigatorProvider navigatorProvider) {
        super("navigation");
        navigatorProvider.getClass();
        this.c = navigatorProvider;
    }

    @Override // androidx.navigation.Navigator
    public NavGraph createDestination() {
        return new NavGraph(this);
    }

    public final StateFlow<List<NavBackStackEntry>> getBackStack() {
        return getState().getBackStack();
    }

    @Override // androidx.navigation.Navigator
    public final void navigate(List list, NavOptions navOptions, Navigator.Extras extras) {
        list.getClass();
        Iterator it = list.iterator();
        while (it.hasNext()) {
            NavBackStackEntry navBackStackEntry = (NavBackStackEntry) it.next();
            NavDestination destination = navBackStackEntry.getDestination();
            destination.getClass();
            NavGraph navGraph = (NavGraph) destination;
            oj1 oj1Var = new oj1();
            oj1Var.element = navBackStackEntry.getArguments();
            int startDestinationId = navGraph.getStartDestinationId();
            String startDestinationRoute = navGraph.getStartDestinationRoute();
            if (startDestinationId == 0 && startDestinationRoute == null) {
                throw new IllegalStateException("no start destination defined via app:startDestination for ".concat(navGraph.getDisplayName()).toString());
            }
            NavDestination navDestinationFindNode = startDestinationRoute != null ? navGraph.findNode(startDestinationRoute, false) : navGraph.getNodes().get(startDestinationId);
            if (navDestinationFindNode == null) {
                jj1.h(b2.q("navigation destination ", navGraph.getStartDestDisplayName(), " is not a direct child of this NavGraph"));
                return;
            }
            if (startDestinationRoute != null) {
                if (!startDestinationRoute.equals(navDestinationFindNode.getRoute())) {
                    NavDestination.DeepLinkMatch deepLinkMatchMatchRoute = navDestinationFindNode.matchRoute(startDestinationRoute);
                    Bundle matchingArgs = deepLinkMatchMatchRoute != null ? deepLinkMatchMatchRoute.getMatchingArgs() : null;
                    if (matchingArgs != null && !matchingArgs.isEmpty()) {
                        z40.INSTANCE.getClass();
                        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                        bundleA.putAll(matchingArgs);
                        Bundle bundle = (Bundle) oj1Var.element;
                        if (bundle != null) {
                            bundleA.putAll(bundle);
                        }
                        oj1Var.element = bundleA;
                    }
                }
                if (navDestinationFindNode.getArguments().isEmpty()) {
                    continue;
                } else {
                    ArrayList arrayListJ = vo.j(navDestinationFindNode.getArguments(), new h6(oj1Var, (byte) 1));
                    if (!arrayListJ.isEmpty()) {
                        t31.d("Cannot navigate to startDestination ", navDestinationFindNode, ". Missing required arguments [", arrayListJ, 93);
                        return;
                    }
                }
            }
            this.c.getNavigator(navDestinationFindNode.getNavigatorName()).navigate(vo.h(getState().createBackStackEntry(navDestinationFindNode, navDestinationFindNode.addInDefaultArgs((Bundle) oj1Var.element))), navOptions, extras);
        }
    }
}
