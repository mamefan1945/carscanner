package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import defpackage.kq0;
import java.util.concurrent.atomic.AtomicReference;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MutableSerializationRegistry {
    public static final MutableSerializationRegistry b = (MutableSerializationRegistry) TinkBugException.exceptionIsBug(new kq0(24));
    public final AtomicReference a = new AtomicReference(new SerializationRegistry.Builder().build());

    public static MutableSerializationRegistry globalInstance() {
        return b;
    }

    public <SerializationT extends Serialization> boolean hasParserForKey(SerializationT serializationt) {
        return ((SerializationRegistry) this.a.get()).hasParserForKey(serializationt);
    }

    public <SerializationT extends Serialization> boolean hasParserForParameters(SerializationT serializationt) {
        return ((SerializationRegistry) this.a.get()).hasParserForParameters(serializationt);
    }

    public <KeyT extends Key, SerializationT extends Serialization> boolean hasSerializerForKey(KeyT keyt, Class<SerializationT> cls) {
        return ((SerializationRegistry) this.a.get()).hasSerializerForKey(keyt, cls);
    }

    public <ParametersT extends Parameters, SerializationT extends Serialization> boolean hasSerializerForParameters(ParametersT parameterst, Class<SerializationT> cls) {
        return ((SerializationRegistry) this.a.get()).hasSerializerForParameters(parameterst, cls);
    }

    public <SerializationT extends Serialization> Key parseKey(SerializationT serializationt, @Nullable SecretKeyAccess secretKeyAccess) {
        return ((SerializationRegistry) this.a.get()).parseKey(serializationt, secretKeyAccess);
    }

    public Key parseKeyWithLegacyFallback(ProtoKeySerialization protoKeySerialization, @Nullable SecretKeyAccess secretKeyAccess) {
        return !hasParserForKey(protoKeySerialization) ? new LegacyProtoKey(protoKeySerialization, secretKeyAccess) : parseKey(protoKeySerialization, secretKeyAccess);
    }

    public <SerializationT extends Serialization> Parameters parseParameters(SerializationT serializationt) {
        return ((SerializationRegistry) this.a.get()).parseParameters(serializationt);
    }

    public Parameters parseParametersWithLegacyFallback(ProtoParametersSerialization protoParametersSerialization) {
        return !hasParserForParameters(protoParametersSerialization) ? new LegacyProtoParameters(protoParametersSerialization) : parseParameters(protoParametersSerialization);
    }

    public synchronized <SerializationT extends Serialization> void registerKeyParser(KeyParser<SerializationT> keyParser) {
        this.a.set(new SerializationRegistry.Builder((SerializationRegistry) this.a.get()).registerKeyParser(keyParser).build());
    }

    public synchronized <KeyT extends Key, SerializationT extends Serialization> void registerKeySerializer(KeySerializer<KeyT, SerializationT> keySerializer) {
        this.a.set(new SerializationRegistry.Builder((SerializationRegistry) this.a.get()).registerKeySerializer(keySerializer).build());
    }

    public synchronized <SerializationT extends Serialization> void registerParametersParser(ParametersParser<SerializationT> parametersParser) {
        this.a.set(new SerializationRegistry.Builder((SerializationRegistry) this.a.get()).registerParametersParser(parametersParser).build());
    }

    public synchronized <ParametersT extends Parameters, SerializationT extends Serialization> void registerParametersSerializer(ParametersSerializer<ParametersT, SerializationT> parametersSerializer) {
        this.a.set(new SerializationRegistry.Builder((SerializationRegistry) this.a.get()).registerParametersSerializer(parametersSerializer).build());
    }

    public <KeyT extends Key, SerializationT extends Serialization> SerializationT serializeKey(KeyT keyt, Class<SerializationT> cls, @Nullable SecretKeyAccess secretKeyAccess) {
        return (SerializationT) ((SerializationRegistry) this.a.get()).serializeKey(keyt, cls, secretKeyAccess);
    }

    public <ParametersT extends Parameters, SerializationT extends Serialization> SerializationT serializeParameters(ParametersT parameterst, Class<SerializationT> cls) {
        return (SerializationT) ((SerializationRegistry) this.a.get()).serializeParameters(parameterst, cls);
    }
}
