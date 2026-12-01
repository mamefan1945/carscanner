package defpackage;

import androidx.room.RoomDatabase;
import androidx.room.util.DBUtil;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sv extends ss {
    public RoomDatabase d;
    public Function1 e;
    public boolean f;
    public boolean g;
    public /* synthetic */ Object h;
    public int i;

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.h = obj;
        this.i |= Integer.MIN_VALUE;
        return DBUtil.performSuspending(null, false, false, null, this);
    }
}
