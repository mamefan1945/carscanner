package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import defpackage.ct1;
import defpackage.dt1;
import defpackage.gi0;
import defpackage.my1;
import java.security.GeneralSecurityException;
import java.util.HashMap;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SerializationRegistry {
    public final HashMap a;
    public final HashMap b;
    public final HashMap c;
    public final HashMap d;

    public SerializationRegistry(Builder builder) {
        this.a = new HashMap(builder.a);
        this.b = new HashMap(builder.b);
        this.c = new HashMap(builder.c);
        this.d = new HashMap(builder.d);
    }

    public <SerializationT extends Serialization> boolean hasParserForKey(SerializationT serializationt) {
        return this.b.containsKey(new ct1(serializationt.getObjectIdentifier(), serializationt.getClass()));
    }

    public <SerializationT extends Serialization> boolean hasParserForParameters(SerializationT serializationt) {
        return this.d.containsKey(new ct1(serializationt.getObjectIdentifier(), serializationt.getClass()));
    }

    public <KeyT extends Key, SerializationT extends Serialization> boolean hasSerializerForKey(KeyT keyt, Class<SerializationT> cls) {
        return this.a.containsKey(new dt1(keyt.getClass(), cls));
    }

    public <ParametersT extends Parameters, SerializationT extends Serialization> boolean hasSerializerForParameters(ParametersT parameterst, Class<SerializationT> cls) {
        return this.c.containsKey(new dt1(parameterst.getClass(), cls));
    }

    public <SerializationT extends Serialization> Key parseKey(SerializationT serializationt, @Nullable SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ct1 ct1Var = new ct1(serializationt.getObjectIdentifier(), serializationt.getClass());
        HashMap map = this.b;
        if (map.containsKey(ct1Var)) {
            return ((KeyParser) map.get(ct1Var)).parseKey(serializationt, secretKeyAccess);
        }
        gi0.h(ct1Var, "No Key Parser for requested key type ", " available");
        return null;
    }

    public <SerializationT extends Serialization> Parameters parseParameters(SerializationT serializationt) throws GeneralSecurityException {
        ct1 ct1Var = new ct1(serializationt.getObjectIdentifier(), serializationt.getClass());
        HashMap map = this.d;
        if (map.containsKey(ct1Var)) {
            return ((ParametersParser) map.get(ct1Var)).parseParameters(serializationt);
        }
        gi0.h(ct1Var, "No Parameters Parser for requested key type ", " available");
        return null;
    }

    public <KeyT extends Key, SerializationT extends Serialization> SerializationT serializeKey(KeyT keyt, Class<SerializationT> cls, @Nullable SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        dt1 dt1Var = new dt1(keyt.getClass(), cls);
        HashMap map = this.a;
        if (map.containsKey(dt1Var)) {
            return (SerializationT) ((KeySerializer) map.get(dt1Var)).serializeKey(keyt, secretKeyAccess);
        }
        gi0.h(dt1Var, "No Key serializer for ", " available");
        return null;
    }

    public <ParametersT extends Parameters, SerializationT extends Serialization> SerializationT serializeParameters(ParametersT parameterst, Class<SerializationT> cls) throws GeneralSecurityException {
        dt1 dt1Var = new dt1(parameterst.getClass(), cls);
        HashMap map = this.c;
        if (map.containsKey(dt1Var)) {
            return (SerializationT) ((ParametersSerializer) map.get(dt1Var)).serializeParameters(parameterst);
        }
        gi0.h(dt1Var, "No Key Format serializer for ", " available");
        return null;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final HashMap a;
        public final HashMap b;
        public final HashMap c;
        public final HashMap d;

        public Builder(SerializationRegistry serializationRegistry) {
            this.a = new HashMap(serializationRegistry.a);
            this.b = new HashMap(serializationRegistry.b);
            this.c = new HashMap(serializationRegistry.c);
            this.d = new HashMap(serializationRegistry.d);
        }

        public SerializationRegistry build() {
            return new SerializationRegistry(this);
        }

        public <SerializationT extends Serialization> Builder registerKeyParser(KeyParser<SerializationT> keyParser) {
            ct1 ct1Var = new ct1(keyParser.getObjectIdentifier(), keyParser.getSerializationClass());
            HashMap map = this.b;
            if (!map.containsKey(ct1Var)) {
                map.put(ct1Var, keyParser);
                return this;
            }
            KeyParser keyParser2 = (KeyParser) map.get(ct1Var);
            if (keyParser2.equals(keyParser) && keyParser.equals(keyParser2)) {
                return this;
            }
            my1.i(ct1Var, "Attempt to register non-equal parser for already existing object of type: ");
            return null;
        }

        public <KeyT extends Key, SerializationT extends Serialization> Builder registerKeySerializer(KeySerializer<KeyT, SerializationT> keySerializer) {
            dt1 dt1Var = new dt1(keySerializer.getKeyClass(), keySerializer.getSerializationClass());
            HashMap map = this.a;
            if (!map.containsKey(dt1Var)) {
                map.put(dt1Var, keySerializer);
                return this;
            }
            KeySerializer keySerializer2 = (KeySerializer) map.get(dt1Var);
            if (keySerializer2.equals(keySerializer) && keySerializer.equals(keySerializer2)) {
                return this;
            }
            my1.i(dt1Var, "Attempt to register non-equal serializer for already existing object of type: ");
            return null;
        }

        public <SerializationT extends Serialization> Builder registerParametersParser(ParametersParser<SerializationT> parametersParser) {
            ct1 ct1Var = new ct1(parametersParser.getObjectIdentifier(), parametersParser.getSerializationClass());
            HashMap map = this.d;
            if (!map.containsKey(ct1Var)) {
                map.put(ct1Var, parametersParser);
                return this;
            }
            ParametersParser parametersParser2 = (ParametersParser) map.get(ct1Var);
            if (parametersParser2.equals(parametersParser) && parametersParser.equals(parametersParser2)) {
                return this;
            }
            my1.i(ct1Var, "Attempt to register non-equal parser for already existing object of type: ");
            return null;
        }

        public <ParametersT extends Parameters, SerializationT extends Serialization> Builder registerParametersSerializer(ParametersSerializer<ParametersT, SerializationT> parametersSerializer) {
            dt1 dt1Var = new dt1(parametersSerializer.getParametersClass(), parametersSerializer.getSerializationClass());
            HashMap map = this.c;
            if (!map.containsKey(dt1Var)) {
                map.put(dt1Var, parametersSerializer);
                return this;
            }
            ParametersSerializer parametersSerializer2 = (ParametersSerializer) map.get(dt1Var);
            if (parametersSerializer2.equals(parametersSerializer) && parametersSerializer.equals(parametersSerializer2)) {
                return this;
            }
            my1.i(dt1Var, "Attempt to register non-equal serializer for already existing object of type: ");
            return null;
        }

        public Builder() {
            this.a = new HashMap();
            this.b = new HashMap();
            this.c = new HashMap();
            this.d = new HashMap();
        }
    }
}
