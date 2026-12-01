package defpackage;

import java.util.Collections;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ck1 {
    public static final ck1 EMPTY = new ck1(Collections.EMPTY_LIST, Collections.EMPTY_MAP);
    public final Map<String, zj1> deserializedFields;
    public final List<zj1> serializedFields;

    public ck1(List list, Map map) {
        this.deserializedFields = map;
        this.serializedFields = list;
    }
}
