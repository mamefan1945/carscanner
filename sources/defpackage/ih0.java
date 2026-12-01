package defpackage;

import java.io.Serializable;
import java.lang.reflect.GenericArrayType;
import java.lang.reflect.Type;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ih0 implements GenericArrayType, Serializable {
    public final Type a;

    public ih0(Type type) {
        Objects.requireNonNull(type);
        this.a = aj2.b(type);
    }

    public final boolean equals(Object obj) {
        return (obj instanceof GenericArrayType) && aj2.f(this, (GenericArrayType) obj);
    }

    @Override // java.lang.reflect.GenericArrayType
    public final Type getGenericComponentType() {
        return this.a;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return aj2.m(this.a) + "[]";
    }
}
