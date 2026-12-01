package defpackage;

import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.keyderivation.PrfBasedKeyDerivationKey;
import com.google.crypto.tink.keyderivation.PrfBasedKeyDerivationParameters;
import com.google.crypto.tink.util.Bytes;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ad1 {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.PrfBasedDeriverKey");
        a = ParametersSerializer.create(new oc1((byte) 21), PrfBasedKeyDerivationParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new oc1((byte) 22), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new oc1((byte) 23), PrfBasedKeyDerivationKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new oc1((byte) 24), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }
}
