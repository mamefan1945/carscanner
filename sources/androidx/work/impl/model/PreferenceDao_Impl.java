package androidx.work.impl.model;

import androidx.lifecycle.LiveData;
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
public final class PreferenceDao_Impl implements PreferenceDao {
    public static final Companion Companion = new Companion(0);
    public final RoomDatabase a;
    public final gy b;

    public PreferenceDao_Impl(RoomDatabase roomDatabase) {
        roomDatabase.getClass();
        this.a = roomDatabase;
        this.b = new gy((byte) 1);
    }

    @Override // androidx.work.impl.model.PreferenceDao
    public Long getLongValue(String str) {
        str.getClass();
        return (Long) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 5));
    }

    @Override // androidx.work.impl.model.PreferenceDao
    public LiveData<Long> getObservableLongValue(String str) {
        str.getClass();
        return this.a.getInvalidationTracker().b(new String[]{"Preference"}, false, new fy(str, (byte) 4));
    }

    @Override // androidx.work.impl.model.PreferenceDao
    public void insertPreference(Preference preference) {
        preference.getClass();
        DBUtil.performBlocking(this.a, false, true, new kc(this, preference, (byte) 6));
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
