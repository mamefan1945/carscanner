package defpackage;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.PrivateKey;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lr0 extends LegacyKeyManagerImpl implements PrivateKeyManager {
    @Override // com.google.crypto.tink.PrivateKeyManager
    public final KeyData a(ByteString byteString) throws GeneralSecurityException {
        Object key = MutableSerializationRegistry.globalInstance().parseKey(ProtoKeySerialization.create(this.a, byteString, this.c, OutputPrefixType.RAW, null), InsecureSecretKeyAccess.get());
        if (!(key instanceof PrivateKey)) {
            p5.j("Key not private key");
            return null;
        }
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) MutableSerializationRegistry.globalInstance().serializeKey(((PrivateKey) key).getPublicKey(), ProtoKeySerialization.class, InsecureSecretKeyAccess.get());
        return KeyData.newBuilder().setTypeUrl(protoKeySerialization.getTypeUrl()).setValue(protoKeySerialization.getValue()).setKeyMaterialType(protoKeySerialization.getKeyMaterialType()).build();
    }
}
