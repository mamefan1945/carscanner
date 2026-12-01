package defpackage;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ac0 {
    public static final int STATUS_OK = 0;
    public static final int STATUS_UNEXPECTED_DATA_PROVIDED = 2;
    public static final int STATUS_WRONG_CERTIFICATES = 1;
    public final boolean a;
    public final List b;

    public ac0() {
        this.a = true;
        this.b = Collections.singletonList(null);
    }

    public ac0(ArrayList arrayList) {
        this.a = false;
        this.b = arrayList;
    }
}
