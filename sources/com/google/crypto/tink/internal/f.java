package com.google.crypto.tink.internal;

import com.google.crypto.tink.Parameters;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f extends ParametersSerializer {
    public final /* synthetic */ ParametersSerializer.ParametersSerializationFunction c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public f(ParametersSerializer.ParametersSerializationFunction parametersSerializationFunction, Class cls, Class cls2) {
        super(cls, cls2);
        this.c = parametersSerializationFunction;
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer
    public final Serialization serializeParameters(Parameters parameters) {
        return this.c.e(parameters);
    }
}
