package androidx.work.impl;

import androidx.room.InvalidationTracker;
import androidx.room.RoomOpenDelegateMarker;
import androidx.work.impl.WorkDatabase_Impl;
import androidx.work.impl.model.DependencyDao;
import androidx.work.impl.model.DependencyDao_Impl;
import androidx.work.impl.model.PreferenceDao;
import androidx.work.impl.model.PreferenceDao_Impl;
import androidx.work.impl.model.RawWorkInfoDao;
import androidx.work.impl.model.RawWorkInfoDao_Impl;
import androidx.work.impl.model.SystemIdInfoDao;
import androidx.work.impl.model.SystemIdInfoDao_Impl;
import androidx.work.impl.model.WorkNameDao;
import androidx.work.impl.model.WorkNameDao_Impl;
import androidx.work.impl.model.WorkProgressDao;
import androidx.work.impl.model.WorkProgressDao_Impl;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.model.WorkSpecDao_Impl;
import androidx.work.impl.model.WorkTagDao;
import androidx.work.impl.model.WorkTagDao_Impl;
import defpackage.j02;
import defpackage.pj1;
import defpackage.r01;
import defpackage.rg2;
import defpackage.tg2;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkDatabase_Impl extends WorkDatabase {
    public static final /* synthetic */ int v = 0;
    public final j02 n;
    public final j02 o;
    public final j02 p;
    public final j02 q;
    public final j02 r;
    public final j02 s;
    public final j02 t;
    public final j02 u;

    public WorkDatabase_Impl() {
        final byte b = 0;
        this.n = new j02(new Function0(this) { // from class: sg2
            public final /* synthetic */ WorkDatabase_Impl b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                byte b2 = b;
                WorkDatabase_Impl workDatabase_Impl = this.b;
                switch (b2) {
                    case 0:
                        int i = WorkDatabase_Impl.v;
                        return new WorkSpecDao_Impl(workDatabase_Impl);
                    case 1:
                        int i2 = WorkDatabase_Impl.v;
                        return new DependencyDao_Impl(workDatabase_Impl);
                    case 2:
                        int i3 = WorkDatabase_Impl.v;
                        return new WorkTagDao_Impl(workDatabase_Impl);
                    case 3:
                        int i4 = WorkDatabase_Impl.v;
                        return new SystemIdInfoDao_Impl(workDatabase_Impl);
                    case 4:
                        int i5 = WorkDatabase_Impl.v;
                        return new WorkNameDao_Impl(workDatabase_Impl);
                    case 5:
                        int i6 = WorkDatabase_Impl.v;
                        return new WorkProgressDao_Impl(workDatabase_Impl);
                    case 6:
                        int i7 = WorkDatabase_Impl.v;
                        return new PreferenceDao_Impl(workDatabase_Impl);
                    default:
                        int i8 = WorkDatabase_Impl.v;
                        return new RawWorkInfoDao_Impl(workDatabase_Impl);
                }
            }
        });
        final byte b2 = 1;
        this.o = new j02(new Function0(this) { // from class: sg2
            public final /* synthetic */ WorkDatabase_Impl b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                byte b3 = b2;
                WorkDatabase_Impl workDatabase_Impl = this.b;
                switch (b3) {
                    case 0:
                        int i = WorkDatabase_Impl.v;
                        return new WorkSpecDao_Impl(workDatabase_Impl);
                    case 1:
                        int i2 = WorkDatabase_Impl.v;
                        return new DependencyDao_Impl(workDatabase_Impl);
                    case 2:
                        int i3 = WorkDatabase_Impl.v;
                        return new WorkTagDao_Impl(workDatabase_Impl);
                    case 3:
                        int i4 = WorkDatabase_Impl.v;
                        return new SystemIdInfoDao_Impl(workDatabase_Impl);
                    case 4:
                        int i5 = WorkDatabase_Impl.v;
                        return new WorkNameDao_Impl(workDatabase_Impl);
                    case 5:
                        int i6 = WorkDatabase_Impl.v;
                        return new WorkProgressDao_Impl(workDatabase_Impl);
                    case 6:
                        int i7 = WorkDatabase_Impl.v;
                        return new PreferenceDao_Impl(workDatabase_Impl);
                    default:
                        int i8 = WorkDatabase_Impl.v;
                        return new RawWorkInfoDao_Impl(workDatabase_Impl);
                }
            }
        });
        final byte b3 = 2;
        this.p = new j02(new Function0(this) { // from class: sg2
            public final /* synthetic */ WorkDatabase_Impl b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                byte b4 = b3;
                WorkDatabase_Impl workDatabase_Impl = this.b;
                switch (b4) {
                    case 0:
                        int i = WorkDatabase_Impl.v;
                        return new WorkSpecDao_Impl(workDatabase_Impl);
                    case 1:
                        int i2 = WorkDatabase_Impl.v;
                        return new DependencyDao_Impl(workDatabase_Impl);
                    case 2:
                        int i3 = WorkDatabase_Impl.v;
                        return new WorkTagDao_Impl(workDatabase_Impl);
                    case 3:
                        int i4 = WorkDatabase_Impl.v;
                        return new SystemIdInfoDao_Impl(workDatabase_Impl);
                    case 4:
                        int i5 = WorkDatabase_Impl.v;
                        return new WorkNameDao_Impl(workDatabase_Impl);
                    case 5:
                        int i6 = WorkDatabase_Impl.v;
                        return new WorkProgressDao_Impl(workDatabase_Impl);
                    case 6:
                        int i7 = WorkDatabase_Impl.v;
                        return new PreferenceDao_Impl(workDatabase_Impl);
                    default:
                        int i8 = WorkDatabase_Impl.v;
                        return new RawWorkInfoDao_Impl(workDatabase_Impl);
                }
            }
        });
        final byte b4 = 3;
        this.q = new j02(new Function0(this) { // from class: sg2
            public final /* synthetic */ WorkDatabase_Impl b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                byte b5 = b4;
                WorkDatabase_Impl workDatabase_Impl = this.b;
                switch (b5) {
                    case 0:
                        int i = WorkDatabase_Impl.v;
                        return new WorkSpecDao_Impl(workDatabase_Impl);
                    case 1:
                        int i2 = WorkDatabase_Impl.v;
                        return new DependencyDao_Impl(workDatabase_Impl);
                    case 2:
                        int i3 = WorkDatabase_Impl.v;
                        return new WorkTagDao_Impl(workDatabase_Impl);
                    case 3:
                        int i4 = WorkDatabase_Impl.v;
                        return new SystemIdInfoDao_Impl(workDatabase_Impl);
                    case 4:
                        int i5 = WorkDatabase_Impl.v;
                        return new WorkNameDao_Impl(workDatabase_Impl);
                    case 5:
                        int i6 = WorkDatabase_Impl.v;
                        return new WorkProgressDao_Impl(workDatabase_Impl);
                    case 6:
                        int i7 = WorkDatabase_Impl.v;
                        return new PreferenceDao_Impl(workDatabase_Impl);
                    default:
                        int i8 = WorkDatabase_Impl.v;
                        return new RawWorkInfoDao_Impl(workDatabase_Impl);
                }
            }
        });
        final byte b5 = 4;
        this.r = new j02(new Function0(this) { // from class: sg2
            public final /* synthetic */ WorkDatabase_Impl b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                byte b6 = b5;
                WorkDatabase_Impl workDatabase_Impl = this.b;
                switch (b6) {
                    case 0:
                        int i = WorkDatabase_Impl.v;
                        return new WorkSpecDao_Impl(workDatabase_Impl);
                    case 1:
                        int i2 = WorkDatabase_Impl.v;
                        return new DependencyDao_Impl(workDatabase_Impl);
                    case 2:
                        int i3 = WorkDatabase_Impl.v;
                        return new WorkTagDao_Impl(workDatabase_Impl);
                    case 3:
                        int i4 = WorkDatabase_Impl.v;
                        return new SystemIdInfoDao_Impl(workDatabase_Impl);
                    case 4:
                        int i5 = WorkDatabase_Impl.v;
                        return new WorkNameDao_Impl(workDatabase_Impl);
                    case 5:
                        int i6 = WorkDatabase_Impl.v;
                        return new WorkProgressDao_Impl(workDatabase_Impl);
                    case 6:
                        int i7 = WorkDatabase_Impl.v;
                        return new PreferenceDao_Impl(workDatabase_Impl);
                    default:
                        int i8 = WorkDatabase_Impl.v;
                        return new RawWorkInfoDao_Impl(workDatabase_Impl);
                }
            }
        });
        final byte b6 = 5;
        this.s = new j02(new Function0(this) { // from class: sg2
            public final /* synthetic */ WorkDatabase_Impl b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                byte b7 = b6;
                WorkDatabase_Impl workDatabase_Impl = this.b;
                switch (b7) {
                    case 0:
                        int i = WorkDatabase_Impl.v;
                        return new WorkSpecDao_Impl(workDatabase_Impl);
                    case 1:
                        int i2 = WorkDatabase_Impl.v;
                        return new DependencyDao_Impl(workDatabase_Impl);
                    case 2:
                        int i3 = WorkDatabase_Impl.v;
                        return new WorkTagDao_Impl(workDatabase_Impl);
                    case 3:
                        int i4 = WorkDatabase_Impl.v;
                        return new SystemIdInfoDao_Impl(workDatabase_Impl);
                    case 4:
                        int i5 = WorkDatabase_Impl.v;
                        return new WorkNameDao_Impl(workDatabase_Impl);
                    case 5:
                        int i6 = WorkDatabase_Impl.v;
                        return new WorkProgressDao_Impl(workDatabase_Impl);
                    case 6:
                        int i7 = WorkDatabase_Impl.v;
                        return new PreferenceDao_Impl(workDatabase_Impl);
                    default:
                        int i8 = WorkDatabase_Impl.v;
                        return new RawWorkInfoDao_Impl(workDatabase_Impl);
                }
            }
        });
        final byte b7 = 6;
        this.t = new j02(new Function0(this) { // from class: sg2
            public final /* synthetic */ WorkDatabase_Impl b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                byte b8 = b7;
                WorkDatabase_Impl workDatabase_Impl = this.b;
                switch (b8) {
                    case 0:
                        int i = WorkDatabase_Impl.v;
                        return new WorkSpecDao_Impl(workDatabase_Impl);
                    case 1:
                        int i2 = WorkDatabase_Impl.v;
                        return new DependencyDao_Impl(workDatabase_Impl);
                    case 2:
                        int i3 = WorkDatabase_Impl.v;
                        return new WorkTagDao_Impl(workDatabase_Impl);
                    case 3:
                        int i4 = WorkDatabase_Impl.v;
                        return new SystemIdInfoDao_Impl(workDatabase_Impl);
                    case 4:
                        int i5 = WorkDatabase_Impl.v;
                        return new WorkNameDao_Impl(workDatabase_Impl);
                    case 5:
                        int i6 = WorkDatabase_Impl.v;
                        return new WorkProgressDao_Impl(workDatabase_Impl);
                    case 6:
                        int i7 = WorkDatabase_Impl.v;
                        return new PreferenceDao_Impl(workDatabase_Impl);
                    default:
                        int i8 = WorkDatabase_Impl.v;
                        return new RawWorkInfoDao_Impl(workDatabase_Impl);
                }
            }
        });
        final byte b8 = 7;
        this.u = new j02(new Function0(this) { // from class: sg2
            public final /* synthetic */ WorkDatabase_Impl b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                byte b9 = b8;
                WorkDatabase_Impl workDatabase_Impl = this.b;
                switch (b9) {
                    case 0:
                        int i = WorkDatabase_Impl.v;
                        return new WorkSpecDao_Impl(workDatabase_Impl);
                    case 1:
                        int i2 = WorkDatabase_Impl.v;
                        return new DependencyDao_Impl(workDatabase_Impl);
                    case 2:
                        int i3 = WorkDatabase_Impl.v;
                        return new WorkTagDao_Impl(workDatabase_Impl);
                    case 3:
                        int i4 = WorkDatabase_Impl.v;
                        return new SystemIdInfoDao_Impl(workDatabase_Impl);
                    case 4:
                        int i5 = WorkDatabase_Impl.v;
                        return new WorkNameDao_Impl(workDatabase_Impl);
                    case 5:
                        int i6 = WorkDatabase_Impl.v;
                        return new WorkProgressDao_Impl(workDatabase_Impl);
                    case 6:
                        int i7 = WorkDatabase_Impl.v;
                        return new PreferenceDao_Impl(workDatabase_Impl);
                    default:
                        int i8 = WorkDatabase_Impl.v;
                        return new RawWorkInfoDao_Impl(workDatabase_Impl);
                }
            }
        });
    }

    @Override // androidx.work.impl.WorkDatabase
    public final DependencyDao b() {
        return (DependencyDao) this.o.getValue();
    }

    @Override // androidx.work.impl.WorkDatabase
    public final PreferenceDao c() {
        return (PreferenceDao) this.t.getValue();
    }

    @Override // androidx.room.RoomDatabase
    public final void clearAllTables() {
        performClear(true, "Dependency", "WorkSpec", "WorkTag", "SystemIdInfo", "WorkName", "WorkProgress", "Preference");
    }

    @Override // androidx.room.RoomDatabase
    public final List createAutoMigrations(Map map) {
        map.getClass();
        ArrayList arrayList = new ArrayList();
        arrayList.add(new rg2(13, (byte) 0, 14));
        arrayList.add(new r01((byte) 1));
        arrayList.add(new rg2(16, (byte) 1, 17));
        arrayList.add(new rg2(17, (byte) 2, 18));
        arrayList.add(new rg2(18, (byte) 3, 19));
        arrayList.add(new r01((byte) 2));
        arrayList.add(new rg2(20, (byte) 4, 21));
        arrayList.add(new rg2(22, (byte) 5, 23));
        arrayList.add(new rg2(23, (byte) 6, 24));
        return arrayList;
    }

    @Override // androidx.room.RoomDatabase
    public final InvalidationTracker createInvalidationTracker() {
        return new InvalidationTracker(this, new LinkedHashMap(), new LinkedHashMap(), "Dependency", "WorkSpec", "WorkTag", "SystemIdInfo", "WorkName", "WorkProgress", "Preference");
    }

    @Override // androidx.room.RoomDatabase
    public final RoomOpenDelegateMarker createOpenDelegate() {
        return new tg2(this);
    }

    @Override // androidx.work.impl.WorkDatabase
    public final RawWorkInfoDao d() {
        return (RawWorkInfoDao) this.u.getValue();
    }

    @Override // androidx.work.impl.WorkDatabase
    public final SystemIdInfoDao e() {
        return (SystemIdInfoDao) this.q.getValue();
    }

    @Override // androidx.work.impl.WorkDatabase
    public final WorkNameDao f() {
        return (WorkNameDao) this.r.getValue();
    }

    @Override // androidx.work.impl.WorkDatabase
    public final WorkProgressDao g() {
        return (WorkProgressDao) this.s.getValue();
    }

    @Override // androidx.room.RoomDatabase
    public final Set getRequiredAutoMigrationSpecClasses() {
        return new LinkedHashSet();
    }

    @Override // androidx.room.RoomDatabase
    public final Map getRequiredTypeConverterClasses() {
        LinkedHashMap linkedHashMap = new LinkedHashMap();
        linkedHashMap.put(pj1.a(WorkSpecDao.class), WorkSpecDao_Impl.Companion.getRequiredConverters());
        linkedHashMap.put(pj1.a(DependencyDao.class), DependencyDao_Impl.Companion.getRequiredConverters());
        linkedHashMap.put(pj1.a(WorkTagDao.class), WorkTagDao_Impl.Companion.getRequiredConverters());
        linkedHashMap.put(pj1.a(SystemIdInfoDao.class), SystemIdInfoDao_Impl.Companion.getRequiredConverters());
        linkedHashMap.put(pj1.a(WorkNameDao.class), WorkNameDao_Impl.Companion.getRequiredConverters());
        linkedHashMap.put(pj1.a(WorkProgressDao.class), WorkProgressDao_Impl.Companion.getRequiredConverters());
        linkedHashMap.put(pj1.a(PreferenceDao.class), PreferenceDao_Impl.Companion.getRequiredConverters());
        linkedHashMap.put(pj1.a(RawWorkInfoDao.class), RawWorkInfoDao_Impl.Companion.getRequiredConverters());
        return linkedHashMap;
    }

    @Override // androidx.work.impl.WorkDatabase
    public final WorkSpecDao h() {
        return (WorkSpecDao) this.n.getValue();
    }

    @Override // androidx.work.impl.WorkDatabase
    public final WorkTagDao i() {
        return (WorkTagDao) this.p.getValue();
    }
}
