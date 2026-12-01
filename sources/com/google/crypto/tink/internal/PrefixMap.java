package com.google.crypto.tink.internal;

import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import defpackage.tc1;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class PrefixMap<P> {
    public static final Bytes b = Bytes.copyFrom(new byte[0]);
    public final Map a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder<P> {
        public final HashMap a = new HashMap();

        public PrefixMap<P> build() {
            return new PrefixMap<>(this.a);
        }

        public Builder<P> put(Bytes bytes, P p) {
            List list;
            if (bytes.size() != 0 && bytes.size() != 5) {
                p5.j("PrefixMap only supports 0 and 5 byte prefixes");
                return null;
            }
            HashMap map = this.a;
            if (map.containsKey(bytes)) {
                list = (List) map.get(bytes);
            } else {
                ArrayList arrayList = new ArrayList();
                map.put(bytes, arrayList);
                list = arrayList;
            }
            list.add(p);
            return this;
        }
    }

    public PrefixMap(HashMap map) {
        this.a = map;
    }

    public Iterable<P> getAllWithMatchingPrefix(byte[] bArr) {
        Bytes bytes = b;
        Map map = this.a;
        List list = (List) map.get(bytes);
        List list2 = bArr.length >= 5 ? (List) map.get(Bytes.copyFrom(bArr, 0, 5)) : null;
        if (list == null && list2 == null) {
            return new ArrayList();
        }
        if (list == null) {
            return list2;
        }
        return list2 == null ? list : new tc1(list2, list);
    }
}
