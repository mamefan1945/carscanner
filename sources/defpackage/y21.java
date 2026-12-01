package defpackage;

import android.os.Bundle;
import androidx.navigation.NavBackStackEntry;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y21 {
    public static final x21 Companion = new x21();
    public static final String KEY_ARGS = "nav-entry-state:args";
    public static final String KEY_DESTINATION_ID = "nav-entry-state:destination-id";
    public static final String KEY_ID = "nav-entry-state:id";
    public static final String KEY_SAVED_STATE = "nav-entry-state:saved-state";
    public final String a;
    public final int b;
    public final Bundle c;
    public final Bundle d;

    public y21(Bundle bundle) {
        bundle.getClass();
        String string = bundle.getString(KEY_ID);
        if (string == null) {
            pw2.g(KEY_ID);
            throw null;
        }
        this.a = string;
        this.b = uy1.d(bundle, KEY_DESTINATION_ID);
        Bundle bundle2 = bundle.getBundle(KEY_ARGS);
        if (bundle2 == null) {
            pw2.g(KEY_ARGS);
            throw null;
        }
        this.c = bundle2;
        Bundle bundle3 = bundle.getBundle(KEY_SAVED_STATE);
        if (bundle3 != null) {
            this.d = bundle3;
        } else {
            pw2.g(KEY_SAVED_STATE);
            throw null;
        }
    }

    public y21(NavBackStackEntry navBackStackEntry, int i) {
        this.a = navBackStackEntry.getId();
        this.b = i;
        this.c = navBackStackEntry.getArguments();
        z40.INSTANCE.getClass();
        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        this.d = bundleA;
        navBackStackEntry.saveState(bundleA);
    }
}
