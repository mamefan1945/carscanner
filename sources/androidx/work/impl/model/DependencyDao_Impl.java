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
public final class DependencyDao_Impl implements DependencyDao {
    public static final Companion Companion = new Companion(0);
    public final RoomDatabase a;
    public final gy b;

    public DependencyDao_Impl(RoomDatabase roomDatabase) {
        roomDatabase.getClass();
        this.a = roomDatabase;
        this.b = new gy((byte) 0);
    }

    @Override // androidx.work.impl.model.DependencyDao
    public List<String> getDependentWorkIds(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 0));
    }

    public List<String> getPrerequisites(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 3));
    }

    @Override // androidx.work.impl.model.DependencyDao
    public boolean hasCompletedAllPrerequisites(String str) {
        str.getClass();
        return ((Boolean) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 2))).booleanValue();
    }

    @Override // androidx.work.impl.model.DependencyDao
    public boolean hasDependents(String str) {
        str.getClass();
        return ((Boolean) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 1))).booleanValue();
    }

    @Override // androidx.work.impl.model.DependencyDao
    public void insertDependency(Dependency dependency) {
        dependency.getClass();
        DBUtil.performBlocking(this.a, false, true, new kc(this, dependency, (byte) 1));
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
