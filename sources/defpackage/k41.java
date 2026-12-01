package defpackage;

import android.os.Bundle;
import androidx.navigation.NavType;
import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class k41 extends NavType {
    public final Class b;

    public k41(Class cls) {
        super(true);
        if (!Serializable.class.isAssignableFrom(cls)) {
            kq0.i(cls, " does not implement Serializable.");
            throw null;
        }
        if (cls.isEnum()) {
            kq0.i(cls, " is an Enum. You should use EnumType instead.");
            throw null;
        }
        this.b = cls;
    }

    @Override // androidx.navigation.NavType
    public final void a(Bundle bundle, String str, Object obj) {
        Serializable serializable = (Serializable) obj;
        serializable.getClass();
        this.b.cast(serializable);
        bundle.putSerializable(str, serializable);
    }

    @Override // androidx.navigation.NavType
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public Serializable parseValue(String str) {
        str.getClass();
        throw new UnsupportedOperationException("Serializables don't support default values.");
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof k41)) {
            return false;
        }
        return im0.c(this.b, ((k41) obj).b);
    }

    @Override // androidx.navigation.NavType
    public final Object get(Bundle bundle, String str) {
        bundle.getClass();
        str.getClass();
        return (Serializable) bundle.get(str);
    }

    @Override // androidx.navigation.NavType
    public String getName() {
        return this.b.getName();
    }

    public final int hashCode() {
        return this.b.hashCode();
    }

    public k41(int i, Class cls) {
        super(false);
        if (Serializable.class.isAssignableFrom(cls)) {
            this.b = cls;
        } else {
            kq0.i(cls, " does not implement Serializable.");
            throw null;
        }
    }
}
