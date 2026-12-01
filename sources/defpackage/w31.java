package defpackage;

import android.net.Uri;
import android.os.Bundle;
import androidx.navigation.NavDeepLink;
import androidx.navigation.NavDestination;
import java.util.ArrayList;
import java.util.LinkedHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w31 {
    public final NavDestination a;
    public String b;
    public final ArrayList c = new ArrayList();
    public final LinkedHashMap d = new LinkedHashMap();
    public int e;
    public String f;
    public j02 g;

    public w31(NavDestination navDestination) {
        this.a = navDestination;
    }

    public final NavDestination.DeepLinkMatch a(String str) {
        NavDeepLink navDeepLink;
        j02 j02Var = this.g;
        if (j02Var == null || (navDeepLink = (NavDeepLink) j02Var.getValue()) == null) {
            return null;
        }
        NavDestination.Companion.getClass();
        String strConcat = "android-app://androidx.navigation/".concat(str);
        l41.INSTANCE.getClass();
        Uri uri = Uri.parse(strConcat);
        uri.getClass();
        Bundle matchingArguments = navDeepLink.getMatchingArguments(uri, this.d);
        if (matchingArguments == null) {
            return null;
        }
        return new NavDestination.DeepLinkMatch(this.a, matchingArguments, navDeepLink.isExactDeepLink(), navDeepLink.b(uri), false, -1);
    }
}
