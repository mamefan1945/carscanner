package androidx.navigation;

import android.os.Bundle;
import defpackage.jj1;
import defpackage.kq0;
import defpackage.pj1;
import defpackage.uy1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavArgument {
    public final NavType a;
    public final boolean b;
    public final boolean c;
    public final Object d;

    public NavArgument(NavType navType, boolean z, Object obj, boolean z2) {
        if (!navType.isNullableAllowed() && z) {
            kq0.i(navType.getName(), " does not allow nullable values");
            throw null;
        }
        if (!z && z2 && obj == null) {
            jj1.l(navType.getName(), "Argument with type ", " has null value but is not nullable.");
            throw null;
        }
        this.a = navType;
        this.b = z;
        this.d = obj;
        this.c = z2;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || NavArgument.class != obj.getClass()) {
            return false;
        }
        NavArgument navArgument = (NavArgument) obj;
        if (this.b != navArgument.b || this.c != navArgument.c || !this.a.equals(navArgument.a)) {
            return false;
        }
        Object obj2 = navArgument.d;
        Object obj3 = this.d;
        if (obj3 != null) {
            return obj3.equals(obj2);
        }
        return obj2 == null;
    }

    public final Object getDefaultValue() {
        return this.d;
    }

    public final NavType<Object> getType() {
        return this.a;
    }

    public final int hashCode() {
        int iHashCode = ((((this.a.hashCode() * 31) + (this.b ? 1 : 0)) * 31) + (this.c ? 1 : 0)) * 31;
        Object obj = this.d;
        return iHashCode + (obj != null ? obj.hashCode() : 0);
    }

    public final boolean isDefaultValuePresent() {
        return this.c;
    }

    public final boolean isNullable() {
        return this.b;
    }

    public final void putDefaultValue(String str, Bundle bundle) {
        Object obj;
        str.getClass();
        bundle.getClass();
        if (!this.c || (obj = this.d) == null) {
            return;
        }
        this.a.a(bundle, str, obj);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(pj1.a(NavArgument.class).getSimpleName());
        sb.append(" Type: " + this.a);
        sb.append(" Nullable: " + this.b);
        if (this.c) {
            sb.append(" DefaultValue: " + this.d);
        }
        return sb.toString();
    }

    public final boolean verify(String str, Bundle bundle) {
        str.getClass();
        bundle.getClass();
        if (!this.b && bundle.containsKey(str) && uy1.f(bundle, str)) {
            return false;
        }
        try {
            this.a.get(bundle, str);
            return true;
        } catch (IllegalStateException unused) {
            return false;
        }
    }
}
