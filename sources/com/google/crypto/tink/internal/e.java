package com.google.crypto.tink.internal;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.util.Bytes;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends ParametersParser {
    public final /* synthetic */ ParametersParser.ParametersParsingFunction c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public e(ParametersParser.ParametersParsingFunction parametersParsingFunction, Bytes bytes, Class cls) {
        super(bytes, cls);
        this.c = parametersParsingFunction;
    }

    @Override // com.google.crypto.tink.internal.ParametersParser
    public final Parameters parseParameters(Serialization serialization) {
        return this.c.d(serialization);
    }
}
