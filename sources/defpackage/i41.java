package defpackage;

import android.os.Bundle;
import android.os.Parcelable;
import androidx.navigation.NavType;
import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i41 extends NavType {
    public final Class b;

    public i41(Class cls) {
        super(true);
        if (Parcelable.class.isAssignableFrom(cls) || Serializable.class.isAssignableFrom(cls)) {
            this.b = cls;
        } else {
            kq0.i(cls, " does not implement Parcelable or Serializable.");
            throw null;
        }
    }

    @Override // androidx.navigation.NavType
    public final void a(Bundle bundle, String str, Object obj) {
        this.b.cast(obj);
        if (obj == null || (obj instanceof Parcelable)) {
            bundle.putParcelable(str, (Parcelable) obj);
        } else if (obj instanceof Serializable) {
            bundle.putSerializable(str, (Serializable) obj);
        }
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || !i41.class.equals(obj.getClass())) {
            return false;
        }
        return im0.c(this.b, ((i41) obj).b);
    }

    @Override // androidx.navigation.NavType
    public final Object get(Bundle bundle, String str) {
        bundle.getClass();
        str.getClass();
        return bundle.get(str);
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
        throw new UnsupportedOperationException("Parcelables don't support default values.");
    }
}
