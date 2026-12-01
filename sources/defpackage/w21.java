package defpackage;

import android.os.Bundle;
import androidx.navigation.NavBackStackEntry;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w21 {
    public final y21 a;

    public w21(Bundle bundle) {
        bundle.getClass();
        bundle.setClassLoader(w21.class.getClassLoader());
        this.a = new y21(bundle);
    }

    public w21(NavBackStackEntry navBackStackEntry) {
        this.a = new y21(navBackStackEntry, navBackStackEntry.getDestination().getId());
    }
}
