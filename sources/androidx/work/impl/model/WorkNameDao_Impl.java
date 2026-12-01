package androidx.work.impl.model;

import androidx.room.RoomDatabase;
import androidx.room.util.DBUtil;
import defpackage.fy;
import defpackage.gy;
import defpackage.kc;
import defpackage.y40;
import java.util.List;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkNameDao_Impl implements WorkNameDao {
    public static final Companion Companion = new Companion(0);
    public final RoomDatabase a;
    public final gy b;

    public WorkNameDao_Impl(RoomDatabase roomDatabase) {
        roomDatabase.getClass();
        this.a = roomDatabase;
        this.b = new gy((byte) 3);
    }

    @Override // androidx.work.impl.model.WorkNameDao
    public List<String> getNamesForWorkSpecId(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 10));
    }

    public List<String> getWorkSpecIdsWithName(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 9));
    }

    @Override // androidx.work.impl.model.WorkNameDao
    public void insert(WorkName workName) {
        workName.getClass();
        DBUtil.performBlocking(this.a, false, true, new kc(this, workName, (byte) 11));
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
