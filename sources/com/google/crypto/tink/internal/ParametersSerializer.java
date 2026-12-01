package com.google.crypto.tink.internal;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.internal.Serialization;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ParametersSerializer<ParametersT extends Parameters, SerializationT extends Serialization> {
    public final Class a;
    public final Class b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ParametersSerializationFunction<ParametersT extends Parameters, SerializationT extends Serialization> {
        ProtoParametersSerialization e(Parameters parameters);
    }

    public ParametersSerializer(Class cls, Class cls2) {
        this.a = cls;
        this.b = cls2;
    }

    public static <ParametersT extends Parameters, SerializationT extends Serialization> ParametersSerializer<ParametersT, SerializationT> create(ParametersSerializationFunction<ParametersT, SerializationT> parametersSerializationFunction, Class<ParametersT> cls, Class<SerializationT> cls2) {
        return new f(parametersSerializationFunction, cls, cls2);
    }

    public Class<ParametersT> getParametersClass() {
        return this.a;
    }

    public Class<SerializationT> getSerializationClass() {
        return this.b;
    }

    public abstract SerializationT serializeParameters(ParametersT parameterst);
}
