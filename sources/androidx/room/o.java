package androidx.room;

import defpackage.b50;
import defpackage.my1;
import java.util.Collections;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o {
    public final InvalidationTracker.Observer a;
    public final int[] b;
    public final String[] c;
    public final Set d;

    public o(InvalidationTracker.Observer observer, int[] iArr, String[] strArr) {
        Set setSingleton;
        observer.getClass();
        iArr.getClass();
        strArr.getClass();
        this.a = observer;
        this.b = iArr;
        this.c = strArr;
        if (iArr.length != strArr.length) {
            my1.k("Check failed.");
            throw null;
        }
        if (strArr.length == 0) {
            setSingleton = b50.INSTANCE;
        } else {
            setSingleton = Collections.singleton(strArr[0]);
            setSingleton.getClass();
        }
        this.d = setSingleton;
    }
}
