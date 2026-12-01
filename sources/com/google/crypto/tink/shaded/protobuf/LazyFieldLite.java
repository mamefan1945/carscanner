package com.google.crypto.tink.shaded.protobuf;

import defpackage.cs;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LazyFieldLite {
    public ByteString a;
    public ExtensionRegistryLite b;
    public volatile ByteString c;
    protected volatile MessageLite value;

    public LazyFieldLite(ExtensionRegistryLite extensionRegistryLite, ByteString byteString) {
        if (extensionRegistryLite == null) {
            cs.h("found null ExtensionRegistry");
            throw null;
        }
        if (byteString == null) {
            cs.h("found null ByteString");
            throw null;
        }
        this.b = extensionRegistryLite;
        this.a = byteString;
    }

    public static LazyFieldLite fromValue(MessageLite messageLite) {
        LazyFieldLite lazyFieldLite = new LazyFieldLite();
        lazyFieldLite.setValue(messageLite);
        return lazyFieldLite;
    }

    public void clear() {
        this.a = null;
        this.value = null;
        this.c = null;
    }

    public boolean containsDefaultInstance() {
        ByteString byteString = this.c;
        ByteString byteString2 = ByteString.EMPTY;
        if (byteString == byteString2) {
            return true;
        }
        if (this.value != null) {
            return false;
        }
        ByteString byteString3 = this.a;
        return byteString3 == null || byteString3 == byteString2;
    }

    public void ensureInitialized(MessageLite messageLite) {
        if (this.value != null) {
            return;
        }
        synchronized (this) {
            if (this.value != null) {
                return;
            }
            try {
                if (this.a != null) {
                    this.value = (MessageLite) messageLite.getParserForType().parseFrom(this.a, this.b);
                    this.c = this.a;
                } else {
                    this.value = messageLite;
                    this.c = ByteString.EMPTY;
                }
            } catch (InvalidProtocolBufferException unused) {
                this.value = messageLite;
                this.c = ByteString.EMPTY;
            }
        }
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof LazyFieldLite)) {
            return false;
        }
        LazyFieldLite lazyFieldLite = (LazyFieldLite) obj;
        MessageLite messageLite = this.value;
        MessageLite messageLite2 = lazyFieldLite.value;
        if (messageLite == null && messageLite2 == null) {
            return toByteString().equals(lazyFieldLite.toByteString());
        }
        if (messageLite == null || messageLite2 == null) {
            return messageLite != null ? messageLite.equals(lazyFieldLite.getValue(messageLite.getDefaultInstanceForType())) : getValue(messageLite2.getDefaultInstanceForType()).equals(messageLite2);
        }
        return messageLite.equals(messageLite2);
    }

    public int getSerializedSize() {
        if (this.c != null) {
            return this.c.size();
        }
        ByteString byteString = this.a;
        if (byteString != null) {
            return byteString.size();
        }
        if (this.value != null) {
            return this.value.getSerializedSize();
        }
        return 0;
    }

    public MessageLite getValue(MessageLite messageLite) {
        ensureInitialized(messageLite);
        return this.value;
    }

    public int hashCode() {
        return 1;
    }

    public void merge(LazyFieldLite lazyFieldLite) {
        ByteString byteString;
        if (lazyFieldLite.containsDefaultInstance()) {
            return;
        }
        if (containsDefaultInstance()) {
            set(lazyFieldLite);
            return;
        }
        if (this.b == null) {
            this.b = lazyFieldLite.b;
        }
        ByteString byteString2 = this.a;
        if (byteString2 != null && (byteString = lazyFieldLite.a) != null) {
            this.a = byteString2.concat(byteString);
            return;
        }
        if (this.value == null && lazyFieldLite.value != null) {
            MessageLite messageLiteBuild = lazyFieldLite.value;
            try {
                messageLiteBuild = messageLiteBuild.toBuilder().mergeFrom(this.a, this.b).build();
            } catch (InvalidProtocolBufferException unused) {
            }
            setValue(messageLiteBuild);
        } else {
            if (this.value == null || lazyFieldLite.value != null) {
                setValue(this.value.toBuilder().mergeFrom(lazyFieldLite.value).build());
                return;
            }
            MessageLite messageLiteBuild2 = this.value;
            try {
                messageLiteBuild2 = messageLiteBuild2.toBuilder().mergeFrom(lazyFieldLite.a, lazyFieldLite.b).build();
            } catch (InvalidProtocolBufferException unused2) {
            }
            setValue(messageLiteBuild2);
        }
    }

    public void mergeFrom(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        if (containsDefaultInstance()) {
            setByteString(codedInputStream.readBytes(), extensionRegistryLite);
            return;
        }
        if (this.b == null) {
            this.b = extensionRegistryLite;
        }
        ByteString byteString = this.a;
        if (byteString != null) {
            setByteString(byteString.concat(codedInputStream.readBytes()), this.b);
        } else {
            try {
                setValue(this.value.toBuilder().mergeFrom(codedInputStream, extensionRegistryLite).build());
            } catch (InvalidProtocolBufferException unused) {
            }
        }
    }

    public void set(LazyFieldLite lazyFieldLite) {
        this.a = lazyFieldLite.a;
        this.value = lazyFieldLite.value;
        this.c = lazyFieldLite.c;
        ExtensionRegistryLite extensionRegistryLite = lazyFieldLite.b;
        if (extensionRegistryLite != null) {
            this.b = extensionRegistryLite;
        }
    }

    public void setByteString(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        if (extensionRegistryLite == null) {
            cs.h("found null ExtensionRegistry");
            return;
        }
        if (byteString == null) {
            cs.h("found null ByteString");
            return;
        }
        this.a = byteString;
        this.b = extensionRegistryLite;
        this.value = null;
        this.c = null;
    }

    public MessageLite setValue(MessageLite messageLite) {
        MessageLite messageLite2 = this.value;
        this.a = null;
        this.c = null;
        this.value = messageLite;
        return messageLite2;
    }

    public ByteString toByteString() {
        if (this.c != null) {
            return this.c;
        }
        ByteString byteString = this.a;
        if (byteString != null) {
            return byteString;
        }
        synchronized (this) {
            try {
                if (this.c != null) {
                    return this.c;
                }
                if (this.value == null) {
                    this.c = ByteString.EMPTY;
                } else {
                    this.c = this.value.toByteString();
                }
                return this.c;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public LazyFieldLite() {
    }
}
