package defpackage;

import androidx.navigation.NavDestination;
import androidx.navigation.internal.NavContext;
import kotlin.sequences.Sequence;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u31 {
    public static String a(NavContext navContext, int i) {
        navContext.getClass();
        return i <= 16777215 ? String.valueOf(i) : navContext.getResourceName(i);
    }

    public static Sequence b(NavDestination navDestination) {
        navDestination.getClass();
        return ts1.G(navDestination, new v2((byte) 23));
    }
}
