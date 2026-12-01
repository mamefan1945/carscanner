package defpackage;

import android.os.Bundle;
import androidx.navigation.NavType;
import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j41 extends NavType {
    public final Class b;

    public j41(Class cls) {
        super(true);
        if (!Serializable.class.isAssignableFrom(cls)) {
            kq0.i(cls, " does not implement Serializable.");
            throw null;
        }
        try {
            this.b = Class.forName("[L" + cls.getName() + ';');
        } catch (ClassNotFoundException e) {
            my1.m(e);
            throw null;
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r3v1, types: [java.io.Serializable, java.io.Serializable[], java.lang.Object] */
    @Override // androidx.navigation.NavType
    public final void a(Bundle bundle, String str, Object obj) {
        ?? r3 = (Serializable[]) obj;
        this.b.cast(r3);
        bundle.putSerializable(str, r3);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || !j41.class.equals(obj.getClass())) {
            return false;
        }
        return im0.c(this.b, ((j41) obj).b);
    }

    @Override // androidx.navigation.NavType
    public final Object get(Bundle bundle, String str) {
        bundle.getClass();
        str.getClass();
        return (Serializable[]) bundle.get(str);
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
        return nb.x((Serializable[]) obj, (Serializable[]) obj2);
    }
}
