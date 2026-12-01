package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.util.Bytes;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class KeyParser<SerializationT extends Serialization> {
    public final Bytes a;
    public final Class b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface KeyParsingFunction<SerializationT extends Serialization> {
        Key f(Serialization serialization, SecretKeyAccess secretKeyAccess);
    }

    public KeyParser(Bytes bytes, Class cls) {
        this.a = bytes;
        this.b = cls;
    }

    public static <SerializationT extends Serialization> KeyParser<SerializationT> create(KeyParsingFunction<SerializationT> keyParsingFunction, Bytes bytes, Class<SerializationT> cls) {
        return new a(keyParsingFunction, bytes, cls);
    }

    public final Bytes getObjectIdentifier() {
        return this.a;
    }

    public final Class<SerializationT> getSerializationClass() {
        return this.b;
    }

    public abstract Key parseKey(SerializationT serializationt, @Nullable SecretKeyAccess secretKeyAccess);
}
