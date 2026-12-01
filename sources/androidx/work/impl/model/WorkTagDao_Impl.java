package androidx.work.impl.model;

import androidx.room.RoomDatabase;
import androidx.room.util.DBUtil;
import defpackage.b2;
import defpackage.fy;
import defpackage.gy;
import defpackage.kc;
import defpackage.y40;
import java.util.List;
import java.util.Set;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkTagDao_Impl implements WorkTagDao {
    public static final Companion Companion = new Companion(0);
    public final RoomDatabase a;
    public final gy b;

    public WorkTagDao_Impl(RoomDatabase roomDatabase) {
        roomDatabase.getClass();
        this.a = roomDatabase;
        this.b = new gy((byte) 4);
    }

    @Override // androidx.work.impl.model.WorkTagDao
    public final /* synthetic */ void a(String str, Set set) {
        b2.b(this, str, set);
    }

    @Override // androidx.work.impl.model.WorkTagDao
    public void deleteByWorkSpecId(String str) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new fy(str, (byte) 26));
    }

    @Override // androidx.work.impl.model.WorkTagDao
    public List<String> getTagsForWorkSpecId(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 27));
    }

    public List<String> getWorkSpecIdsWithTag(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 28));
    }

    @Override // androidx.work.impl.model.WorkTagDao
    public void insert(WorkTag workTag) {
        workTag.getClass();
        DBUtil.performBlocking(this.a, false, true, new kc(this, workTag, (byte) 15));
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
