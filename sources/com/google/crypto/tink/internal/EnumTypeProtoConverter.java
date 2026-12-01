package com.google.crypto.tink.internal;

import com.google.errorprone.annotations.Immutable;
import defpackage.my1;
import java.lang.Enum;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class EnumTypeProtoConverter<E extends Enum<E>, O> {
    public final Map a;
    public final Map b;

    public EnumTypeProtoConverter(Map map, Map map2) {
        this.a = map;
        this.b = map2;
    }

    public static <E extends Enum<E>, O> Builder<E, O> builder() {
        return new Builder<>(0);
    }

    public O fromProtoEnum(E e) throws GeneralSecurityException {
        O o = (O) this.a.get(e);
        if (o != null) {
            return o;
        }
        my1.i(e, "Unable to convert proto enum: ");
        return null;
    }

    public E toProtoEnum(O o) throws GeneralSecurityException {
        E e = (E) this.b.get(o);
        if (e != null) {
            return e;
        }
        my1.i(o, "Unable to convert object enum: ");
        return null;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder<E extends Enum<E>, O> {
        public final HashMap a;
        public final HashMap b;

        private Builder() {
            this.a = new HashMap();
            this.b = new HashMap();
        }

        public Builder<E, O> add(E e, O o) {
            this.a.put(e, o);
            this.b.put(o, e);
            return this;
        }

        public EnumTypeProtoConverter<E, O> build() {
            return new EnumTypeProtoConverter<>(Collections.unmodifiableMap(this.a), Collections.unmodifiableMap(this.b));
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
