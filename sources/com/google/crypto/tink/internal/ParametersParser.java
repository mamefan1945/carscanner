package com.google.crypto.tink.internal;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.util.Bytes;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ParametersParser<SerializationT extends Serialization> {
    public final Bytes a;
    public final Class b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ParametersParsingFunction<SerializationT extends Serialization> {
        Parameters d(Serialization serialization);
    }

    public ParametersParser(Bytes bytes, Class cls) {
        this.a = bytes;
        this.b = cls;
    }

    public static <SerializationT extends Serialization> ParametersParser<SerializationT> create(ParametersParsingFunction<SerializationT> parametersParsingFunction, Bytes bytes, Class<SerializationT> cls) {
        return new e(parametersParsingFunction, bytes, cls);
    }

    public final Bytes getObjectIdentifier() {
        return this.a;
    }

    public final Class<SerializationT> getSerializationClass() {
        return this.b;
    }

    public abstract Parameters parseParameters(SerializationT serializationt);
}
