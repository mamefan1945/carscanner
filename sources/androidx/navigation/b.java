package androidx.navigation;

import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends Navigator<NavDestination> {
    @Override // androidx.navigation.Navigator
    public final NavDestination createDestination() {
        return new NavDestination("permissive");
    }

    @Override // androidx.navigation.Navigator
    public final NavDestination navigate(NavDestination navDestination, Bundle bundle, NavOptions navOptions, Navigator.Extras extras) {
        navDestination.getClass();
        throw new IllegalStateException("navigate is not supported");
    }

    @Override // androidx.navigation.Navigator
    public final boolean popBackStack() {
        throw new IllegalStateException("popBackStack is not supported");
    }
}
