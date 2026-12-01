package androidx.navigation;

import android.os.Bundle;
import defpackage.im0;
import defpackage.px2;
import defpackage.qw;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavAction {
    public final int a;
    public NavOptions b;
    public Bundle c;

    public /* synthetic */ NavAction(int i, NavOptions navOptions, Bundle bundle, int i2, qw qwVar) {
        this(i, (i2 & 2) != 0 ? null : navOptions, (i2 & 4) != 0 ? null : bundle);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof NavAction)) {
            return false;
        }
        NavAction navAction = (NavAction) obj;
        if (this.a != navAction.a || !im0.c(this.b, navAction.b)) {
            return false;
        }
        Bundle bundle = this.c;
        Bundle bundle2 = navAction.c;
        if (im0.c(bundle, bundle2)) {
            return true;
        }
        return (bundle == null || bundle2 == null || !px2.h(bundle, bundle2)) ? false : true;
    }

    public final Bundle getDefaultArguments() {
        return this.c;
    }

    public final int getDestinationId() {
        return this.a;
    }

    public final NavOptions getNavOptions() {
        return this.b;
    }

    public final int hashCode() {
        int i = this.a * 31;
        NavOptions navOptions = this.b;
        int iHashCode = i + (navOptions != null ? navOptions.hashCode() : 0);
        Bundle bundle = this.c;
        if (bundle != null) {
            return px2.i(bundle) + (iHashCode * 31);
        }
        return iHashCode;
    }

    public final void setDefaultArguments(Bundle bundle) {
        this.c = bundle;
    }

    public final void setNavOptions(NavOptions navOptions) {
        this.b = navOptions;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("NavAction(0x");
        sb.append(Integer.toHexString(this.a));
        sb.append(")");
        if (this.b != null) {
            sb.append(" navOptions=");
            sb.append(this.b);
        }
        return sb.toString();
    }

    public NavAction(int i, NavOptions navOptions) {
        this(i, navOptions, null, 4, null);
    }

    public NavAction(int i, NavOptions navOptions, Bundle bundle) {
        this.a = i;
        this.b = navOptions;
        this.c = bundle;
    }

    public NavAction(int i) {
        this(i, null, null, 6, null);
    }
}
