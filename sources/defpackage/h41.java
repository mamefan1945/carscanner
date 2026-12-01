package defpackage;

import android.os.Bundle;
import android.os.Parcelable;
import androidx.navigation.NavType;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h41 extends NavType {
    public final Class b;

    public h41(Class cls) {
        super(true);
        if (!Parcelable.class.isAssignableFrom(cls)) {
            kq0.i(cls, " does not implement Parcelable.");
            throw null;
        }
        try {
            this.b = Class.forName("[L" + cls.getName() + ';');
        } catch (ClassNotFoundException e) {
            my1.m(e);
            throw null;
        }
    }

    @Override // androidx.navigation.NavType
    public final void a(Bundle bundle, String str, Object obj) {
        Parcelable[] parcelableArr = (Parcelable[]) obj;
        this.b.cast(parcelableArr);
        bundle.putParcelableArray(str, parcelableArr);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || !h41.class.equals(obj.getClass())) {
            return false;
        }
        return im0.c(this.b, ((h41) obj).b);
    }

    @Override // androidx.navigation.NavType
    public final Object get(Bundle bundle, String str) {
        bundle.getClass();
        str.getClass();
        return (Parcelable[]) bundle.get(str);
    }

    @Override // androidx.navigation.NavType
    public final String getName() {
        return this.b.getName();
    }

    public final int hashCode() {
        return this.b.hashCode();
    }

    @Override // androidx.navigation.NavType
    public final Object parseValue(String str) {
        str.getClass();
        throw new UnsupportedOperationException("Arrays don't support default values.");
    }

    @Override // androidx.navigation.NavType
    public final boolean valueEquals(Object obj, Object obj2) {
        return nb.x((Parcelable[]) obj, (Parcelable[]) obj2);
    }
}
