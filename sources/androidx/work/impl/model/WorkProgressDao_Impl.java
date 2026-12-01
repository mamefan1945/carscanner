package androidx.work.impl.model;

import androidx.room.RoomDatabase;
import androidx.room.util.DBUtil;
import androidx.work.Data;
import defpackage.bh2;
import defpackage.fy;
import defpackage.kc;
import defpackage.vs1;
import defpackage.y40;
import java.util.List;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkProgressDao_Impl implements WorkProgressDao {
    public static final Companion Companion = new Companion(0);
    public final RoomDatabase a;
    public final bh2 b;

    public WorkProgressDao_Impl(RoomDatabase roomDatabase) {
        roomDatabase.getClass();
        this.a = roomDatabase;
        this.b = new bh2();
    }

    @Override // androidx.work.impl.model.WorkProgressDao
    public void delete(String str) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new fy(str, (byte) 12));
    }

    @Override // androidx.work.impl.model.WorkProgressDao
    public void deleteAll() {
        DBUtil.performBlocking(this.a, false, true, new vs1((byte) 5));
    }

    public Data getProgressForWorkSpecId(String str) {
        str.getClass();
        return (Data) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 11));
    }

    @Override // androidx.work.impl.model.WorkProgressDao
    public void insert(WorkProgress workProgress) {
        workProgress.getClass();
        DBUtil.performBlocking(this.a, false, true, new kc(this, workProgress, (byte) 12));
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final List<KClass<?>> getRequiredConverters() {
            return y40.INSTANCE;
        }

        private Companion() {
        }
    }
}
