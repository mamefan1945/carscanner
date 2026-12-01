package com.google.crypto.tink.shaded.protobuf;

import defpackage.p92;
import defpackage.rs0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m2 implements rs0 {
    public final Internal.ProtobufList a(long j, Object obj) {
        Internal.ProtobufList protobufList = (Internal.ProtobufList) p92.l(j, obj);
        if (protobufList.isModifiable()) {
            return protobufList;
        }
        int size = protobufList.size();
        Internal.ProtobufList protobufListMutableCopyWithCapacity = protobufList.mutableCopyWithCapacity(size == 0 ? 10 : size * 2);
        p92.t(j, obj, protobufListMutableCopyWithCapacity);
        return protobufListMutableCopyWithCapacity;
    }
}
