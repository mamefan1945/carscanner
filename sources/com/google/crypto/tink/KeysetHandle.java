package com.google.crypto.tink;

import com.google.crypto.tink.config.GlobalTinkFlags;
import com.google.crypto.tink.internal.InternalConfiguration;
import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.EncryptedKeyset;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyStatusType;
import com.google.crypto.tink.proto.Keyset;
import com.google.crypto.tink.proto.KeysetInfo;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.tinkkey.KeyAccess;
import com.google.crypto.tink.tinkkey.KeyHandle;
import com.google.crypto.tink.tinkkey.internal.InternalKeyHandle;
import com.google.crypto.tink.tinkkey.internal.ProtoKey;
import com.google.errorprone.annotations.Immutable;
import defpackage.aa2;
import defpackage.b2;
import defpackage.kq0;
import defpackage.my1;
import defpackage.nq0;
import defpackage.p5;
import java.nio.charset.Charset;
import java.security.GeneralSecurityException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class KeysetHandle implements KeysetHandleInterface {
    public final Keyset a;
    public final List b;
    public final MonitoringAnnotations c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class Entry implements KeysetHandleInterface.Entry {
        public final Key a;
        public final KeyStatus b;
        public final int c;
        public final boolean d;

        public Entry(Key key, KeyStatus keyStatus, int i, boolean z) {
            this.a = key;
            this.b = keyStatus;
            this.c = i;
            this.d = z;
        }

        @Override // com.google.crypto.tink.internal.KeysetHandleInterface.Entry
        public int getId() {
            return this.c;
        }

        @Override // com.google.crypto.tink.internal.KeysetHandleInterface.Entry
        public Key getKey() {
            return this.a;
        }

        @Override // com.google.crypto.tink.internal.KeysetHandleInterface.Entry
        public KeyStatus getStatus() {
            return this.b;
        }

        @Override // com.google.crypto.tink.internal.KeysetHandleInterface.Entry
        public boolean isPrimary() {
            return this.d;
        }
    }

    public KeysetHandle(Keyset keyset, List list, MonitoringAnnotations monitoringAnnotations) throws GeneralSecurityException {
        this.a = keyset;
        this.b = list;
        this.c = monitoringAnnotations;
        if (GlobalTinkFlags.validateKeysetsOnParsing.getValue()) {
            HashSet hashSet = new HashSet();
            for (Keyset.Key key : keyset.getKeyList()) {
                if (hashSet.contains(Integer.valueOf(key.getKeyId()))) {
                    throw new GeneralSecurityException("KeyID " + key.getKeyId() + " is duplicated in the keyset, and Tink is configured to reject such keysets with the flag validateKeysetsOnParsing.");
                }
                hashSet.add(Integer.valueOf(key.getKeyId()));
            }
            if (hashSet.contains(Integer.valueOf(keyset.getPrimaryKeyId()))) {
                return;
            }
            p5.j("Primary key id not found in keyset, and Tink is configured to reject such keysets with the flag validateKeysetsOnParsing.");
            throw null;
        }
    }

    public static void a(Keyset keyset) throws GeneralSecurityException {
        if (keyset == null || keyset.getKeyCount() <= 0) {
            p5.j("empty keyset");
        }
    }

    public static void b(Keyset keyset) throws GeneralSecurityException {
        for (Keyset.Key key : keyset.getKeyList()) {
            if (key.getKeyData().getKeyMaterialType() == KeyData.KeyMaterialType.UNKNOWN_KEYMATERIAL || key.getKeyData().getKeyMaterialType() == KeyData.KeyMaterialType.SYMMETRIC || key.getKeyData().getKeyMaterialType() == KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE) {
                throw new GeneralSecurityException("keyset contains key material of type " + key.getKeyData().getKeyMaterialType().name() + " for type url " + key.getKeyData().getTypeUrl());
            }
        }
    }

    public static Keyset.Key c(Key key, KeyStatus keyStatus, int i) throws GeneralSecurityException {
        KeyStatusType keyStatusType;
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) MutableSerializationRegistry.globalInstance().serializeKey(key, ProtoKeySerialization.class, InsecureSecretKeyAccess.get());
        Integer idRequirementOrNull = protoKeySerialization.getIdRequirementOrNull();
        if (idRequirementOrNull != null && idRequirementOrNull.intValue() != i) {
            p5.j("Wrong ID set for key with ID requirement");
            return null;
        }
        if (KeyStatus.ENABLED.equals(keyStatus)) {
            keyStatusType = KeyStatusType.ENABLED;
        } else if (KeyStatus.DISABLED.equals(keyStatus)) {
            keyStatusType = KeyStatusType.DISABLED;
        } else {
            if (!KeyStatus.DESTROYED.equals(keyStatus)) {
                my1.k("Unknown key status");
                return null;
            }
            keyStatusType = KeyStatusType.DESTROYED;
        }
        return Keyset.Key.newBuilder().setKeyData(KeyData.newBuilder().setTypeUrl(protoKeySerialization.getTypeUrl()).setValue(protoKeySerialization.getValue()).setKeyMaterialType(protoKeySerialization.getKeyMaterialType())).setStatus(keyStatusType).setKeyId(i).setOutputPrefixType(protoKeySerialization.getOutputPrefixType()).build();
    }

    @Deprecated
    public static final KeysetHandle createFromKey(KeyHandle keyHandle, KeyAccess keyAccess) {
        KeysetManager keysetManagerAdd = KeysetManager.withEmptyKeyset().add(keyHandle);
        keysetManagerAdd.setPrimary(keysetManagerAdd.getKeysetHandle().getKeysetInfo().getKeyInfo(0).getKeyId());
        return keysetManagerAdd.getKeysetHandle();
    }

    public static final KeysetHandle d(Keyset keyset) throws GeneralSecurityException {
        a(keyset);
        return new KeysetHandle(keyset, e(keyset), MonitoringAnnotations.EMPTY);
    }

    public static List e(Keyset keyset) throws GeneralSecurityException {
        ArrayList arrayList = new ArrayList(keyset.getKeyCount());
        for (Keyset.Key key : keyset.getKeyList()) {
            int keyId = key.getKeyId();
            try {
                arrayList.add(new Entry(g(key), f(key.getStatus()), keyId, keyId == keyset.getPrimaryKeyId()));
            } catch (GeneralSecurityException e) {
                if (GlobalTinkFlags.validateKeysetsOnParsing.getValue()) {
                    kq0.m("Parsing of a single key failed (maybe wrong status?) and Tink is configured via validateKeysetsOnParsing to reject such keysets.", e);
                    return null;
                }
                arrayList.add(null);
            }
        }
        return Collections.unmodifiableList(arrayList);
    }

    public static KeyStatus f(KeyStatusType keyStatusType) throws GeneralSecurityException {
        int i = nq0.a[keyStatusType.ordinal()];
        if (i == 1) {
            return KeyStatus.ENABLED;
        }
        if (i == 2) {
            return KeyStatus.DISABLED;
        }
        if (i == 3) {
            return KeyStatus.DESTROYED;
        }
        p5.j("Unknown key status");
        return null;
    }

    public static Key g(Keyset.Key key) {
        return MutableSerializationRegistry.globalInstance().parseKeyWithLegacyFallback(ProtoKeySerialization.create(key.getKeyData().getTypeUrl(), key.getKeyData().getValue(), key.getKeyData().getKeyMaterialType(), key.getOutputPrefixType(), key.getOutputPrefixType() == OutputPrefixType.RAW ? null : Integer.valueOf(key.getKeyId())), InsecureSecretKeyAccess.get());
    }

    public static Builder.Entry generateEntryFromParameters(Parameters parameters) {
        return new Builder.Entry(parameters);
    }

    public static Builder.Entry generateEntryFromParametersName(String str) {
        return new Builder.Entry(MutableParametersRegistry.globalInstance().get(str));
    }

    public static final KeysetHandle generateNew(Parameters parameters) {
        return newBuilder().addEntry(generateEntryFromParameters(parameters).withRandomId().makePrimary()).build();
    }

    public static Builder.Entry importKey(Key key) {
        Builder.Entry entry = new Builder.Entry(key);
        Integer idRequirementOrNull = key.getIdRequirementOrNull();
        if (idRequirementOrNull != null) {
            entry.withFixedId(idRequirementOrNull.intValue());
        }
        return entry;
    }

    public static Builder newBuilder(KeysetHandle keysetHandle) {
        Builder builder = new Builder();
        for (int i = 0; i < keysetHandle.size(); i++) {
            Entry entry = (Entry) keysetHandle.b.get(i);
            if (entry == null) {
                builder.b = new GeneralSecurityException(b2.k(i, "Keyset-Entry in original keyset at position ", " has wrong status or key parsing failed"));
                return builder;
            }
            Builder.Entry entryWithFixedId = importKey(entry.getKey()).withFixedId(entry.getId());
            entryWithFixedId.setStatus(entry.getStatus());
            if (entry.isPrimary()) {
                entryWithFixedId.makePrimary();
            }
            builder.addEntry(entryWithFixedId);
        }
        return builder;
    }

    @Deprecated
    public static final KeysetHandle read(KeysetReader keysetReader, Aead aead) {
        return readWithAssociatedData(keysetReader, aead, new byte[0]);
    }

    @Deprecated
    public static final KeysetHandle readNoSecret(byte[] bArr) throws GeneralSecurityException {
        try {
            Keyset from = Keyset.parseFrom(bArr, ExtensionRegistryLite.getEmptyRegistry());
            b(from);
            return d(from);
        } catch (InvalidProtocolBufferException unused) {
            p5.j("invalid keyset");
            return null;
        }
    }

    @Deprecated
    public static final KeysetHandle readWithAssociatedData(KeysetReader keysetReader, Aead aead, byte[] bArr) throws GeneralSecurityException {
        EncryptedKeyset encrypted = keysetReader.readEncrypted();
        if (encrypted == null || encrypted.getEncryptedKeyset().size() == 0) {
            p5.j("empty keyset");
            return null;
        }
        try {
            Keyset from = Keyset.parseFrom(aead.decrypt(encrypted.getEncryptedKeyset().toByteArray(), bArr), ExtensionRegistryLite.getEmptyRegistry());
            a(from);
            return d(from);
        } catch (InvalidProtocolBufferException unused) {
            p5.j("invalid keyset, corrupted key material");
            return null;
        }
    }

    public boolean equalsKeyset(KeysetHandle keysetHandle) {
        if (size() != keysetHandle.size()) {
            return false;
        }
        boolean z = false;
        for (int i = 0; i < size(); i++) {
            Entry entry = (Entry) this.b.get(i);
            Entry entry2 = (Entry) keysetHandle.b.get(i);
            if (entry == null) {
                return false;
            }
            boolean z2 = entry.d;
            if (entry2 == null || entry2.d != z2 || !entry2.b.equals(entry.b) || entry2.c != entry.c || !entry2.a.equalsKey(entry.a)) {
                return false;
            }
            z |= z2;
        }
        return z;
    }

    @Override // com.google.crypto.tink.internal.KeysetHandleInterface
    public Entry getAt(int i) {
        if (i < 0 || i >= size()) {
            kq0.n(b2.t(i, "Invalid index ", " for keyset of size "), size());
            return null;
        }
        List list = this.b;
        if (list.get(i) != null) {
            return (Entry) list.get(i);
        }
        my1.k(b2.k(i, "Keyset-Entry at position ", " has wrong status or key parsing failed"));
        return null;
    }

    @Deprecated
    public List<KeyHandle> getKeys() {
        ArrayList arrayList = new ArrayList();
        for (Keyset.Key key : this.a.getKeyList()) {
            arrayList.add(new InternalKeyHandle(new ProtoKey(key.getKeyData(), KeyTemplate.a(key.getOutputPrefixType())), key.getStatus(), key.getKeyId()));
        }
        return Collections.unmodifiableList(arrayList);
    }

    @Deprecated
    public KeysetInfo getKeysetInfo() {
        return aa2.a(this.a);
    }

    @Override // com.google.crypto.tink.internal.KeysetHandleInterface
    public Entry getPrimary() {
        for (Entry entry : this.b) {
            if (entry != null && entry.isPrimary()) {
                if (entry.getStatus() == KeyStatus.ENABLED) {
                    return entry;
                }
                my1.k("Keyset has primary which isn't enabled");
                return null;
            }
        }
        my1.k("Keyset has no valid primary");
        return null;
    }

    public <P> P getPrimitive(Configuration configuration, Class<P> cls) throws GeneralSecurityException {
        if (!(configuration instanceof InternalConfiguration)) {
            p5.j("Currently only subclasses of InternalConfiguration are accepted");
            return null;
        }
        InternalConfiguration internalConfiguration = (InternalConfiguration) configuration;
        Charset charset = aa2.UTF_8;
        Keyset keyset = this.a;
        int primaryKeyId = keyset.getPrimaryKeyId();
        boolean z = true;
        int i = 0;
        boolean z2 = false;
        for (Keyset.Key key : keyset.getKeyList()) {
            if (key.getStatus() == KeyStatusType.ENABLED) {
                if (!key.hasKeyData()) {
                    throw new GeneralSecurityException(String.format("key %d has no key data", Integer.valueOf(key.getKeyId())));
                }
                if (key.getOutputPrefixType() == OutputPrefixType.UNKNOWN_PREFIX) {
                    throw new GeneralSecurityException(String.format("key %d has unknown prefix", Integer.valueOf(key.getKeyId())));
                }
                if (key.getStatus() == KeyStatusType.UNKNOWN_STATUS) {
                    throw new GeneralSecurityException(String.format("key %d has unknown status", Integer.valueOf(key.getKeyId())));
                }
                if (key.getKeyId() == primaryKeyId) {
                    if (z2) {
                        p5.j("keyset contains multiple primary keys");
                        return null;
                    }
                    z2 = true;
                }
                if (key.getKeyData().getKeyMaterialType() != KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC) {
                    z = false;
                }
                i++;
            }
        }
        if (i == 0) {
            p5.j("keyset must contain at least one ENABLED key");
            return null;
        }
        if (!z2 && !z) {
            p5.j("keyset doesn't contain a valid primary key");
            return null;
        }
        for (int i2 = 0; i2 < size(); i2++) {
            if (this.b.get(i2) == null) {
                Keyset.Key key2 = keyset.getKey(i2);
                StringBuilder sbT = b2.t(i2, "Key parsing of key with index ", " and type_url ");
                sbT.append(key2.getKeyData().getTypeUrl());
                sbT.append(" failed, unable to get primitive");
                throw new GeneralSecurityException(sbT.toString());
            }
        }
        return (P) internalConfiguration.wrap(this, this.c, cls);
    }

    public KeysetHandle getPublicKeysetHandle() throws GeneralSecurityException {
        Keyset.Key keyBuild;
        Entry entry;
        Keyset keyset = this.a;
        if (keyset == null) {
            p5.j("cleartext keyset is not available");
            return null;
        }
        Keyset.Builder builderNewBuilder = Keyset.newBuilder();
        List<Entry> list = this.b;
        ArrayList arrayList = new ArrayList(list.size());
        int i = 0;
        for (Entry entry2 : list) {
            if (entry2 == null || !(entry2.getKey() instanceof PrivateKey)) {
                Keyset.Key key = keyset.getKey(i);
                KeyData keyData = key.getKeyData();
                if (keyData.getKeyMaterialType() != KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE) {
                    p5.j("The keyset contains a non-private key");
                    return null;
                }
                keyBuild = key.toBuilder().setKeyData(Registry.getPublicKeyData(keyData.getTypeUrl(), keyData.getValue())).build();
                try {
                    Key keyG = g(keyBuild);
                    int keyId = keyBuild.getKeyId();
                    entry = new Entry(keyG, f(keyBuild.getStatus()), keyId, keyId == keyset.getPrimaryKeyId());
                } catch (GeneralSecurityException unused) {
                    entry = null;
                }
            } else {
                Key publicKey = ((PrivateKey) entry2.getKey()).getPublicKey();
                entry = new Entry(publicKey, entry2.getStatus(), entry2.getId(), entry2.isPrimary());
                keyBuild = c(publicKey, entry2.getStatus(), entry2.getId());
            }
            builderNewBuilder.addKey(keyBuild);
            arrayList.add(entry);
            i++;
        }
        builderNewBuilder.setPrimaryKeyId(keyset.getPrimaryKeyId());
        return new KeysetHandle(builderNewBuilder.build(), arrayList, this.c);
    }

    @Deprecated
    public KeyHandle primaryKey() throws GeneralSecurityException {
        Keyset keyset = this.a;
        int primaryKeyId = keyset.getPrimaryKeyId();
        for (Keyset.Key key : keyset.getKeyList()) {
            if (key.getKeyId() == primaryKeyId) {
                return new InternalKeyHandle(new ProtoKey(key.getKeyData(), KeyTemplate.a(key.getOutputPrefixType())), key.getStatus(), key.getKeyId());
            }
        }
        p5.j("No primary key found in keyset.");
        return null;
    }

    @Override // com.google.crypto.tink.internal.KeysetHandleInterface
    public int size() {
        return this.b.size();
    }

    public final String toString() {
        return getKeysetInfo().toString();
    }

    @Deprecated
    public void write(KeysetWriter keysetWriter, Aead aead) {
        writeWithAssociatedData(keysetWriter, aead, new byte[0]);
    }

    @Deprecated
    public void writeNoSecret(KeysetWriter keysetWriter) throws GeneralSecurityException {
        Keyset keyset = this.a;
        b(keyset);
        keysetWriter.write(keyset);
    }

    @Deprecated
    public void writeWithAssociatedData(KeysetWriter keysetWriter, Aead aead, byte[] bArr) {
        Keyset keyset = this.a;
        keysetWriter.write(EncryptedKeyset.newBuilder().setEncryptedKeyset(ByteString.copyFrom(aead.encrypt(keyset.toByteArray(), bArr))).setKeysetInfo(aa2.a(keyset)).build());
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final ArrayList a = new ArrayList();
        public GeneralSecurityException b = null;
        public MonitoringAnnotations c = MonitoringAnnotations.EMPTY;
        public boolean d = false;

        public Builder addEntry(Entry entry) {
            if (entry.f != null) {
                my1.k("Entry has already been added to a KeysetHandle.Builder");
                return null;
            }
            boolean z = entry.a;
            ArrayList arrayList = this.a;
            if (z) {
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    ((Entry) obj).a = false;
                }
            }
            entry.f = this;
            arrayList.add(entry);
            return this;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public KeysetHandle build() throws GeneralSecurityException {
            int iRandKeyId;
            KeysetHandle keysetHandle;
            Entry entry;
            Keyset.Key keyC;
            if (this.b != null) {
                throw new GeneralSecurityException("Cannot build keyset due to error in original", this.b);
            }
            KeysetHandle keysetHandle2 = null;
            if (this.d) {
                p5.j("KeysetHandle.Builder#build must only be called once");
                return null;
            }
            this.d = true;
            Keyset.Builder builderNewBuilder = Keyset.newBuilder();
            ArrayList arrayList = this.a;
            ArrayList arrayList2 = new ArrayList(arrayList.size());
            int i = 0;
            while (true) {
                int size = arrayList.size() - 1;
                b bVar = b.b;
                if (i >= size) {
                    HashSet hashSet = new HashSet();
                    int size2 = arrayList.size();
                    Integer numValueOf = null;
                    int i2 = 0;
                    while (i2 < size2) {
                        Object obj = arrayList.get(i2);
                        i2++;
                        Entry entry2 = (Entry) obj;
                        KeyStatus keyStatus = entry2.b;
                        Parameters parameters = entry2.d;
                        if (keyStatus == null) {
                            KeysetHandle keysetHandle3 = keysetHandle2;
                            p5.j("Key Status not set.");
                            return keysetHandle3;
                        }
                        b bVar2 = entry2.e;
                        if (bVar2 == null) {
                            KeysetHandle keysetHandle4 = keysetHandle2;
                            p5.j("No ID was set (with withFixedId or withRandomId)");
                            return keysetHandle4;
                        }
                        if (bVar2 == bVar) {
                            iRandKeyId = 0;
                            while (true) {
                                if (iRandKeyId != 0 && !hashSet.contains(Integer.valueOf(iRandKeyId))) {
                                    break;
                                }
                                iRandKeyId = Util.randKeyId();
                            }
                        } else {
                            iRandKeyId = bVar2.a;
                        }
                        if (hashSet.contains(Integer.valueOf(iRandKeyId))) {
                            throw new GeneralSecurityException(b2.k(iRandKeyId, "Id ", " is used twice in the keyset"));
                        }
                        hashSet.add(Integer.valueOf(iRandKeyId));
                        Key key = entry2.c;
                        if (key != null) {
                            KeyStatus keyStatus2 = entry2.b;
                            keysetHandle = keysetHandle2;
                            entry = new Entry(key, keyStatus2, iRandKeyId, entry2.a);
                            keyC = KeysetHandle.c(key, keyStatus2, iRandKeyId);
                        } else {
                            keysetHandle = keysetHandle2;
                            Key keyCreateKey = MutableKeyCreationRegistry.globalInstance().createKey(parameters, parameters.hasIdRequirement() ? Integer.valueOf(iRandKeyId) : keysetHandle);
                            KeyStatus keyStatus3 = entry2.b;
                            entry = new Entry(keyCreateKey, keyStatus3, iRandKeyId, entry2.a);
                            keyC = KeysetHandle.c(keyCreateKey, keyStatus3, iRandKeyId);
                        }
                        builderNewBuilder.addKey(keyC);
                        if (entry2.a) {
                            if (numValueOf != null) {
                                p5.j("Two primaries were set");
                                return keysetHandle;
                            }
                            numValueOf = Integer.valueOf(iRandKeyId);
                            if (entry2.b != KeyStatus.ENABLED) {
                                p5.j("Primary key is not enabled");
                                return keysetHandle;
                            }
                        }
                        arrayList2.add(entry);
                        keysetHandle2 = keysetHandle;
                    }
                    KeysetHandle keysetHandle5 = keysetHandle2;
                    if (numValueOf == null) {
                        p5.j("No primary was set");
                        return keysetHandle5;
                    }
                    builderNewBuilder.setPrimaryKeyId(numValueOf.intValue());
                    Keyset keysetBuild = builderNewBuilder.build();
                    KeysetHandle.a(keysetBuild);
                    return new KeysetHandle(keysetBuild, arrayList2, this.c);
                }
                if (((Entry) arrayList.get(i)).e == bVar && ((Entry) arrayList.get(i + 1)).e != bVar) {
                    p5.j("Entries with 'withRandomId()' may only be followed by other entries with 'withRandomId()'.");
                    return null;
                }
                i++;
            }
        }

        public Builder deleteAt(int i) {
            this.a.remove(i);
            return this;
        }

        public Entry getAt(int i) {
            return (Entry) this.a.get(i);
        }

        @Deprecated
        public Entry removeAt(int i) {
            return (Entry) this.a.remove(i);
        }

        public Builder setMonitoringAnnotations(MonitoringAnnotations monitoringAnnotations) {
            this.c = monitoringAnnotations;
            return this;
        }

        public int size() {
            return this.a.size();
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Entry {
            public boolean a;
            public KeyStatus b;
            public final Key c;
            public final Parameters d;
            public b e;
            public Builder f;

            public Entry(Key key) {
                this.b = KeyStatus.ENABLED;
                this.e = null;
                this.f = null;
                this.c = key;
                this.d = null;
            }

            public KeyStatus getStatus() {
                return this.b;
            }

            public boolean isPrimary() {
                return this.a;
            }

            public Entry makePrimary() {
                Builder builder = this.f;
                if (builder != null) {
                    ArrayList arrayList = builder.a;
                    int size = arrayList.size();
                    int i = 0;
                    while (i < size) {
                        Object obj = arrayList.get(i);
                        i++;
                        ((Entry) obj).a = false;
                    }
                }
                this.a = true;
                return this;
            }

            public Entry setStatus(KeyStatus keyStatus) {
                this.b = keyStatus;
                return this;
            }

            public Entry withFixedId(int i) {
                this.e = new b(i);
                return this;
            }

            public Entry withRandomId() {
                this.e = b.b;
                return this;
            }

            public Entry(Parameters parameters) {
                this.b = KeyStatus.ENABLED;
                this.e = null;
                this.f = null;
                this.c = null;
                this.d = parameters;
            }
        }
    }

    @Deprecated
    public static final KeysetHandle readNoSecret(KeysetReader keysetReader) throws GeneralSecurityException {
        try {
            return readNoSecret(keysetReader.read().toByteArray());
        } catch (InvalidProtocolBufferException unused) {
            p5.j("invalid keyset");
            return null;
        }
    }

    @Deprecated
    public static final KeysetHandle generateNew(com.google.crypto.tink.proto.KeyTemplate keyTemplate) {
        return generateNew(TinkProtoParametersFormat.parse(keyTemplate.toByteArray()));
    }

    public static final KeysetHandle generateNew(KeyTemplate keyTemplate) {
        return generateNew(keyTemplate.toParameters());
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    @Deprecated
    public <P> P getPrimitive(Class<P> cls) {
        return (P) getPrimitive(RegistryConfiguration.get(), cls);
    }
}
