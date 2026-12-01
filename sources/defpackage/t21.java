package defpackage;

import android.os.Bundle;
import androidx.lifecycle.Lifecycle;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavDestination;
import androidx.navigation.internal.NavContext;
import java.util.UUID;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t21 {
    public static NavBackStackEntry a(t21 t21Var, NavContext navContext, NavDestination navDestination, Bundle bundle, Lifecycle.State state, n41 n41Var) {
        t21Var.getClass();
        String string = UUID.randomUUID().toString();
        string.getClass();
        t21Var.getClass();
        navDestination.getClass();
        state.getClass();
        return new NavBackStackEntry(navContext, navDestination, bundle, state, n41Var, string, null, null);
    }
}
